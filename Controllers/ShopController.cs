using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Data;
using PlasticBagsFactory.Models;

namespace PlasticBagsFactory.Controllers;

public class CartItemVm
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Size { get; set; } = "Medium";
    public string Color { get; set; } = "Transparent";
    public decimal WeightKg { get; set; } = 1.0m;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}

public class ShopController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private const string CartKey = "BagStoreCart";

    public ShopController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search, string? category, string? sort)
    {
        var query = _context.Products.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
            query = query.Where(p => p.ProductType == category);

        query = sort switch
        {
            "price_desc" => query.OrderByDescending(p => p.Price),
            _ => query.OrderBy(p => p.Price)
        };

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Sort = sort;
        ViewBag.CartCount = GetCart().Sum(c => c.Quantity);

        return View(await query.ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, string? size = null, string? color = null, decimal? weightKg = null)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null || !product.IsActive) return NotFound();

        var cart = GetCart();
        var itemSize = string.IsNullOrWhiteSpace(size) ? product.DefaultSize : size;
        var itemColor = string.IsNullOrWhiteSpace(color) ? product.DefaultColor : color;
        var itemWeight = weightKg ?? product.DefaultWeightKg;

        var existing = cart.FirstOrDefault(c => c.ProductId == productId && c.Size == itemSize && c.Color == itemColor);
        if (existing != null)
        {
            existing.Quantity += Math.Max(1, quantity);
        }
        else
        {
            cart.Add(new CartItemVm
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Size = itemSize,
                Color = itemColor,
                WeightKg = itemWeight,
                Quantity = Math.Max(1, quantity),
                UnitPrice = product.Price
            });
        }

        SaveCart(cart);
        TempData["Success"] = $"{product.Name} added to your cart.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Cart()
    {
        return View(GetCart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int index)
    {
        var cart = GetCart();
        if (index >= 0 && index < cart.Count)
        {
            cart.RemoveAt(index);
            SaveCart(cart);
        }
        return RedirectToAction(nameof(Cart));
    }

    [Authorize(Roles = "Customer")]
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = GetCart();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);
        ViewBag.FullName = user?.FullName ?? "";
        ViewBag.PhoneNumber = user?.PhoneNumber ?? "";
        ViewBag.Address = user?.Address ?? "";
        return View(cart);
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(string fullName, string phoneNumber, string deliveryAddress, string paymentMethod, string? promoCode)
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction(nameof(Index));

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        decimal subtotal = cart.Sum(c => c.LineTotal);
        decimal shipping = 75m;
        decimal discount = string.Equals(promoCode?.Trim(), "FACTORY10", StringComparison.OrdinalIgnoreCase) ? subtotal * 0.10m : 0m;
        decimal total = subtotal + shipping - discount;

        var order = new Order
        {
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            CustomerId = user.Id,
            OrderDate = DateTime.UtcNow,
            Status = "Pending",
            PaymentMethod = paymentMethod,
            // Card / MobileWallet simulated as Paid via gateway (never storing card details!)
            PaymentStatus = paymentMethod == "CashOnDelivery" ? "Pending" : "Paid",
            DeliveryAddress = deliveryAddress,
            PhoneNumber = phoneNumber,
            Subtotal = subtotal,
            ShippingFee = shipping,
            Discount = discount,
            TotalAmount = total,
            Items = cart.Select(c => new OrderItem
            {
                ProductId = c.ProductId,
                Size = c.Size,
                Color = c.Color,
                WeightKg = c.WeightKg,
                Quantity = c.Quantity,
                UnitPrice = c.UnitPrice,
                LineTotal = c.LineTotal
            }).ToList()
        };

        _context.Orders.Add(order);

        // Automatically update finished product inventory on sale
        foreach (var item in cart)
        {
            var prod = await _context.Products.FindAsync(item.ProductId);
            if (prod != null)
            {
                prod.StockQuantity = Math.Max(0, prod.StockQuantity - item.Quantity);
            }
        }

        await _context.SaveChangesAsync();

        // Generate Invoice automatically
        _context.Invoices.Add(new Invoice
        {
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{order.Id}",
            OrderId = order.Id,
            IssuedDate = DateTime.UtcNow,
            Amount = order.TotalAmount,
            PaymentMethod = order.PaymentMethod,
            PaymentStatus = order.PaymentStatus
        });
        await _context.SaveChangesAsync();

        HttpContext.Session.Remove(CartKey);
        TempData["Success"] = $"Order {order.OrderNumber} placed successfully!";
        return RedirectToAction(nameof(MyOrders));
    }

    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> MyOrders()
    {
        var user = await _userManager.GetUserAsync(User);
        var orders = await _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Where(o => o.CustomerId == user!.Id)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestCancel(int orderId)
    {
        var user = await _userManager.GetUserAsync(User);
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == user!.Id);
        if (order == null) return NotFound();

        if (order.Status == "Pending")
        {
            order.Status = "Cancelled";
        }
        else if (order.Status == "InProduction")
        {
            order.Status = "CancellationRequested";
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Cancellation update submitted for {order.OrderNumber}.";
        return RedirectToAction(nameof(MyOrders));
    }

    private List<CartItemVm> GetCart()
    {
        var json = HttpContext.Session.GetString(CartKey);
        return string.IsNullOrEmpty(json)
            ? new List<CartItemVm>()
            : JsonSerializer.Deserialize<List<CartItemVm>>(json) ?? new List<CartItemVm>();
    }

    private void SaveCart(List<CartItemVm> cart)
    {
        HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));
    }
}
