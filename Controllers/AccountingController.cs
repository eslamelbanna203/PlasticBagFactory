using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Data;
using PlasticBagsFactory.Models;
using PlasticBagsFactory.Services;

namespace PlasticBagsFactory.Controllers;

[Authorize(Roles = "Accountant,Manager")]
public class AccountingController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AuditService _audit;

    public AccountingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AuditService audit)
    {
        _context = context;
        _userManager = userManager;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        var invoices = await _context.Invoices
            .Include(i => i.Order)
            .ThenInclude(o => o!.Customer)
            .OrderByDescending(i => i.IssuedDate)
            .ToListAsync();

        var salaries = await _context.SalaryRecords
            .Include(s => s.Worker)
            .OrderByDescending(s => s.Year).ThenByDescending(s => s.Month)
            .ToListAsync();

        var supplierPayments = await _context.SupplierPayments
            .Include(sp => sp.PurchaseOrder)
            .ThenInclude(po => po!.Supplier)
            .OrderByDescending(sp => sp.PaymentDate)
            .ToListAsync();

        ViewBag.Workers = await _userManager.GetUsersInRoleAsync("Worker");
        ViewBag.PendingPOs = await _context.PurchaseOrders
            .Include(po => po.Supplier)
            .Where(po => po.Status == "Delivered" || po.Status == "Confirmed")
            .ToListAsync();
        ViewBag.Salaries = salaries;
        ViewBag.SupplierPayments = supplierPayments;
        ViewBag.TotalSales = invoices.Sum(i => i.Amount);
        ViewBag.TotalSalaries = salaries.Sum(s => s.NetSalary);
        ViewBag.TotalPurchases = supplierPayments.Sum(p => p.Amount);
        ViewBag.AuditLogs = await _context.AuditLogs.OrderByDescending(a => a.Timestamp).Take(20).ToListAsync();

        return View(invoices);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkInvoicePaid(int invoiceId)
    {
        var invoice = await _context.Invoices.Include(i => i.Order).FirstOrDefaultAsync(i => i.Id == invoiceId);
        if (invoice == null) return NotFound();

        invoice.PaymentStatus = "Paid";
        if (invoice.Order != null)
            invoice.Order.PaymentStatus = "Paid";

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Invoice {invoice.InvoiceNumber} marked as Paid.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CalculateSalary(string workerId, int month, int year, decimal bonus = 0m, decimal deductions = 0m)
    {
        var worker = await _userManager.FindByIdAsync(workerId);
        if (worker == null) return NotFound();

        var totalHours = await _context.AttendanceRecords
            .Where(a => a.WorkerId == workerId && a.Date.Month == month && a.Date.Year == year)
            .SumAsync(a => (decimal?)a.HoursWorked) ?? 0m;

        decimal baseRate = worker.HourlyRate > 0 ? worker.HourlyRate : 50m;
        decimal calculated = totalHours * baseRate;
        decimal net = Math.Max(0m, calculated + bonus - deductions);

        var accountant = await _userManager.GetUserAsync(User);
        var record = new SalaryRecord
        {
            WorkerId = workerId,
            Month = month,
            Year = year,
            TotalHours = totalHours,
            BaseRate = baseRate,
            CalculatedSalary = calculated,
            Bonus = bonus,
            Deductions = deductions,
            NetSalary = net,
            IsPaid = false,
            CalculatedById = accountant?.Id,
            CalculatedDate = DateTime.UtcNow
        };

        _context.SalaryRecords.Add(record);
        await _context.SaveChangesAsync();

        await _audit.LogAsync(accountant?.Id, accountant?.FullName ?? "Accountant", "CalculateSalary", "SalaryRecord", record.Id.ToString(), $"Calculated salary for {worker.FullName} ({month}/{year}): Net L.E. {net:N2}");
        TempData["Success"] = $"Salary calculated for {worker.FullName}: L.E. {net:N2} ({totalHours} hrs).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PaySupplier(int purchaseOrderId, decimal amount, string paymentMethod, string? referenceNumber)
    {
        var accountant = await _userManager.GetUserAsync(User);
        _context.SupplierPayments.Add(new SupplierPayment
        {
            PurchaseOrderId = purchaseOrderId,
            Amount = amount,
            PaymentMethod = paymentMethod,
            ReferenceNumber = referenceNumber,
            PaidById = accountant?.Id
        });
        await _context.SaveChangesAsync();

        await _audit.LogAsync(accountant?.Id, accountant?.FullName ?? "Accountant", "PaySupplier", "SupplierPayment", purchaseOrderId.ToString(), $"Paid L.E. {amount:N2} via {paymentMethod}");
        TempData["Success"] = "Supplier payment recorded.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> PrintInvoice(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Order)
            .ThenInclude(o => o!.Customer)
            .Include(i => i.Order)
            .ThenInclude(o => o!.Items)
            .ThenInclude(it => it.Product)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (invoice == null) return NotFound();
        return View(invoice);
    }

    public async Task<IActionResult> ExportInvoicesCsv()
    {
        var invoices = await _context.Invoices.Include(i => i.Order).ThenInclude(o => o!.Customer).ToListAsync();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("InvoiceNumber,Customer,IssuedDate,Amount,PaymentMethod,PaymentStatus");
        foreach (var i in invoices)
        {
            sb.AppendLine($"{i.InvoiceNumber},\"{i.Order?.Customer?.FullName}\",{i.IssuedDate:yyyy-MM-dd},{i.Amount},{i.PaymentMethod},{i.PaymentStatus}");
        }
        return File(System.Text.Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "SalesInvoices.csv");
    }

    public async Task<IActionResult> ExportSalariesCsv()
    {
        var salaries = await _context.SalaryRecords.Include(s => s.Worker).ToListAsync();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Worker,Month,Year,TotalHours,BaseRate,Bonus,Deductions,NetSalary");
        foreach (var s in salaries)
        {
            sb.AppendLine($"\"{s.Worker?.FullName}\",{s.Month},{s.Year},{s.TotalHours},{s.BaseRate},{s.Bonus},{s.Deductions},{s.NetSalary}");
        }
        return File(System.Text.Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "WorkerSalaries.csv");
    }
}
