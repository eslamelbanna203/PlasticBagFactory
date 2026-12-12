using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Data;
using PlasticBagsFactory.Models;
using PlasticBagsFactory.Services;

namespace PlasticBagsFactory.Controllers;

[Authorize(Roles = "Manager,Supervisor,Accountant")]
public class InventoryController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AuditService _audit;

    public InventoryController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AuditService audit)
    {
        _context = context;
        _userManager = userManager;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        var materials = await _context.RawMaterials.OrderBy(m => m.Name).ToListAsync();
        var purchaseOrders = await _context.PurchaseOrders
            .Include(po => po.RawMaterial)
            .Include(po => po.Supplier)
            .OrderByDescending(po => po.OrderDate)
            .ToListAsync();

        ViewBag.Suppliers = await _userManager.GetUsersInRoleAsync("Supplier");
        ViewBag.PurchaseOrders = purchaseOrders;
        return View(materials);
    }

    [Authorize(Roles = "Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMaterial(string name, string unit, decimal quantityInStock, decimal minimumThreshold, decimal unitPrice)
    {
        var material = new RawMaterial
        {
            Name = name,
            Unit = unit,
            QuantityInStock = quantityInStock,
            MinimumThreshold = minimumThreshold,
            UnitPrice = unitPrice,
            LastUpdated = DateTime.UtcNow
        };
        _context.RawMaterials.Add(material);
        await _context.SaveChangesAsync();

        var user = await _userManager.GetUserAsync(User);
        await _audit.LogAsync(user?.Id, user?.FullName ?? "Manager", "Create", "RawMaterial", material.Id.ToString(), $"Added {name} ({quantityInStock} {unit})");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendPurchaseOrder(string supplierId, int rawMaterialId, decimal quantity, DateTime? expectedDeliveryDate)
    {
        var material = await _context.RawMaterials.FindAsync(rawMaterialId);
        if (material == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var po = new PurchaseOrder
        {
            PONumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100, 999)}",
            SupplierId = supplierId,
            RawMaterialId = rawMaterialId,
            Quantity = quantity,
            TotalCost = quantity * material.UnitPrice,
            OrderDate = DateTime.UtcNow,
            ExpectedDeliveryDate = expectedDeliveryDate ?? DateTime.Today.AddDays(5),
            Status = "Sent",
            CreatedById = user?.Id
        };

        _context.PurchaseOrders.Add(po);
        await _context.SaveChangesAsync();

        await _audit.LogAsync(user?.Id, user?.FullName ?? "Manager", "SendPO", "PurchaseOrder", po.Id.ToString(), $"Sent PO {po.PONumber} for {quantity} {material.Unit} of {material.Name}");
        TempData["Success"] = $"Purchase Order {po.PONumber} sent to supplier.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReceiveMaterials(int purchaseOrderId)
    {
        var po = await _context.PurchaseOrders.Include(p => p.RawMaterial).FirstOrDefaultAsync(p => p.Id == purchaseOrderId);
        if (po == null) return NotFound();

        if (po.Status != "Delivered")
        {
            po.Status = "Delivered";
            if (po.RawMaterial != null)
            {
                po.RawMaterial.QuantityInStock += po.Quantity;
                po.RawMaterial.LastUpdated = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();

            var user = await _userManager.GetUserAsync(User);
            await _audit.LogAsync(user?.Id, user?.FullName ?? "Manager", "ReceiveMaterials", "RawMaterial", po.RawMaterialId.ToString(), $"Received {po.Quantity} into stock from {po.PONumber}");
            TempData["Success"] = $"Materials from {po.PONumber} received into stock.";
        }
        return RedirectToAction(nameof(Index));
    }
}
