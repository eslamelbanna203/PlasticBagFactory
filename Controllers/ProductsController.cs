using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Data;
using PlasticBagsFactory.Models;
using PlasticBagsFactory.Services;

namespace PlasticBagsFactory.Controllers;

[Authorize(Roles = "Manager,Accountant,Supervisor")]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AuditService _audit;

    public ProductsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AuditService audit)
    {
        _context = context;
        _userManager = userManager;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? category, string? status)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.SKU.Contains(search));

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
            query = query.Where(p => p.ProductType == category);

        var products = await query.OrderBy(p => p.Id).ToListAsync();

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
            products = products.Where(p => p.AvailabilityStatus == status).ToList();

        ViewBag.TotalInventory = await _context.Products.SumAsync(p => p.StockQuantity);
        ViewBag.MaterialAlerts = await _context.RawMaterials.CountAsync(m => m.QuantityInStock <= m.MinimumThreshold);
        ViewBag.ActiveProducts = await _context.Products.CountAsync(p => p.IsActive);
        ViewBag.EstimatedRevenue = await _context.Orders.Where(o => o.Status != "Cancelled").SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Status = status;

        return View(products);
    }

    [HttpGet]
    public IActionResult Create() => View(new Product());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product model)
    {
        if (!ModelState.IsValid) return View(model);

        _context.Products.Add(model);
        await _context.SaveChangesAsync();

        var user = await _userManager.GetUserAsync(User);
        await _audit.LogAsync(user?.Id, user?.FullName ?? "Admin", "Create", "Product", model.Id.ToString(), $"Added product {model.Name} ({model.SKU}) at L.E. {model.Price}");

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var existing = await _context.Products.FindAsync(id);
        if (existing == null) return NotFound();

        existing.SKU = model.SKU;
        existing.Name = model.Name;
        existing.ProductType = model.ProductType;
        existing.Description = model.Description;
        existing.Price = model.Price;
        existing.StockQuantity = model.StockQuantity;
        existing.ReorderLevel = model.ReorderLevel;
        existing.DefaultSize = model.DefaultSize;
        existing.DefaultColor = model.DefaultColor;
        existing.DefaultWeightKg = model.DefaultWeightKg;
        existing.IsActive = model.IsActive;

        await _context.SaveChangesAsync();

        var user = await _userManager.GetUserAsync(User);
        await _audit.LogAsync(user?.Id, user?.FullName ?? "Admin", "Update", "Product", existing.Id.ToString(), $"Updated product {existing.Name}: Price={existing.Price}, Stock={existing.StockQuantity}");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            var user = await _userManager.GetUserAsync(User);
            await _audit.LogAsync(user?.Id, user?.FullName ?? "Admin", "Delete", "Product", id.ToString(), $"Deleted product {product.Name}");
        }
        return RedirectToAction(nameof(Index));
    }
}
