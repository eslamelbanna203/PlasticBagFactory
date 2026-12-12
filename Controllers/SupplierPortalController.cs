using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Data;
using PlasticBagsFactory.Models;

namespace PlasticBagsFactory.Controllers;

[Authorize(Roles = "Supplier")]
public class SupplierPortalController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public SupplierPortalController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var pos = await _context.PurchaseOrders
            .Include(po => po.RawMaterial)
            .Where(po => po.SupplierId == user!.Id)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();

        return View(pos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmOrder(int id, DateTime? expectedDeliveryDate)
    {
        var user = await _userManager.GetUserAsync(User);
        var po = await _context.PurchaseOrders.FirstOrDefaultAsync(p => p.Id == id && p.SupplierId == user!.Id);
        if (po == null) return NotFound();

        po.Status = "Confirmed";
        if (expectedDeliveryDate.HasValue)
            po.ExpectedDeliveryDate = expectedDeliveryDate.Value;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Purchase Order {po.PONumber} confirmed.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReportProblem(int id, string problemNote)
    {
        var user = await _userManager.GetUserAsync(User);
        var po = await _context.PurchaseOrders.FirstOrDefaultAsync(p => p.Id == id && p.SupplierId == user!.Id);
        if (po == null) return NotFound();

        po.Status = "ProblemReported";
        po.ProblemNote = problemNote;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Problem reported for {po.PONumber}.";
        return RedirectToAction(nameof(Index));
    }
}
