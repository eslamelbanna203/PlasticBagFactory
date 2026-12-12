using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Data;
using PlasticBagsFactory.Models;
using PlasticBagsFactory.Services;

namespace PlasticBagsFactory.Controllers;

[Authorize(Roles = "Manager")]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AuditService _audit;

    public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AuditService audit)
    {
        _context = context;
        _userManager = userManager;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        if (order.Status == "Pending")
        {
            order.Status = "InProduction";
            await _context.SaveChangesAsync();
            var user = await _userManager.GetUserAsync(User);
            await _audit.LogAsync(user?.Id, user?.FullName ?? "Manager", "ApproveOrder", "Order", order.Id.ToString(), $"Approved {order.OrderNumber} for production");
            TempData["Success"] = $"Order {order.OrderNumber} approved for production.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmCancel(int id)
    {
        var order = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        if (order.Status != "Cancelled")
        {
            order.Status = "Cancelled";
            foreach (var item in order.Items)
            {
                var prod = await _context.Products.FindAsync(item.ProductId);
                if (prod != null) prod.StockQuantity += item.Quantity;
            }
            await _context.SaveChangesAsync();
            var user = await _userManager.GetUserAsync(User);
            await _audit.LogAsync(user?.Id, user?.FullName ?? "Manager", "CancelOrder", "Order", order.Id.ToString(), $"Confirmed cancellation of {order.OrderNumber} and restored stock");
            TempData["Success"] = $"Order {order.OrderNumber} cancelled and stock restored.";
        }
        return RedirectToAction(nameof(Index));
    }
}
