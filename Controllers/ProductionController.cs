using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Data;
using PlasticBagsFactory.Models;
using PlasticBagsFactory.Services;

namespace PlasticBagsFactory.Controllers;

[Authorize(Roles = "Supervisor,Manager,Worker")]
public class ProductionController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AuditService _audit;

    public ProductionController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AuditService audit)
    {
        _context = context;
        _userManager = userManager;
        _audit = audit;
    }

    [Authorize(Roles = "Supervisor,Manager")]
    public async Task<IActionResult> Index()
    {
        var tasks = await _context.ProductionTasks
            .Include(t => t.AssignedWorker)
            .Include(t => t.Order)
            .OrderByDescending(t => t.AssignedDate)
            .ToListAsync();

        ViewBag.Workers = await _userManager.GetUsersInRoleAsync("Worker");
        ViewBag.PendingOrders = await _context.Orders
            .Where(o => o.Status == "Pending" || o.Status == "InProduction")
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        ViewBag.AttendanceToday = await _context.AttendanceRecords
            .Include(a => a.Worker)
            .Where(a => a.Date == DateTime.Today)
            .ToListAsync();

        return View(tasks);
    }

    [Authorize(Roles = "Supervisor,Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTask(int? orderId, string workerId, string machineName, int targetQuantity, string? notes)
    {
        var supervisor = await _userManager.GetUserAsync(User);
        var task = new ProductionTask
        {
            OrderId = orderId,
            AssignedWorkerId = workerId,
            SupervisorId = supervisor!.Id,
            MachineName = machineName,
            TargetQuantity = targetQuantity,
            Status = "Pending",
            Notes = notes
        };

        _context.ProductionTasks.Add(task);

        if (orderId.HasValue)
        {
            var order = await _context.Orders.FindAsync(orderId.Value);
            if (order != null && order.Status == "Pending")
                order.Status = "InProduction";
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Production task assigned to worker.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Supervisor,Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordAttendance(string workerId, DateTime date, TimeSpan checkInTime, TimeSpan checkOutTime, string status, string source = "Fingerprint")
    {
        var supervisor = await _userManager.GetUserAsync(User);
        decimal hours = status == "Absent" ? 0m : Math.Max(0m, (decimal)(checkOutTime - checkInTime).TotalHours);

        _context.AttendanceRecords.Add(new AttendanceRecord
        {
            WorkerId = workerId,
            Date = date.Date,
            CheckInTime = checkInTime,
            CheckOutTime = checkOutTime,
            HoursWorked = Math.Round(hours, 2),
            Status = status,
            Source = source,
            RecordedById = supervisor?.Id
        });
        await _context.SaveChangesAsync();

        TempData["Success"] = "Attendance recorded successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Supervisor,Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportAttendanceCsv(IFormFile csvFile)
    {
        if (csvFile == null || csvFile.Length == 0)
        {
            TempData["Error"] = "Please select a valid CSV file.";
            return RedirectToAction(nameof(Index));
        }

        var supervisor = await _userManager.GetUserAsync(User);
        int imported = 0;
        using var reader = new StreamReader(csvFile.OpenReadStream());
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("Email", StringComparison.OrdinalIgnoreCase)) continue;
            var parts = line.Split(',');
            if (parts.Length < 4) continue;

            var worker = await _userManager.FindByEmailAsync(parts[0].Trim());
            if (worker == null) continue;

            if (DateTime.TryParse(parts[1].Trim(), out var date) &&
                TimeSpan.TryParse(parts[2].Trim(), out var checkIn) &&
                TimeSpan.TryParse(parts[3].Trim(), out var checkOut))
            {
                decimal hours = Math.Max(0m, (decimal)(checkOut - checkIn).TotalHours);
                _context.AttendanceRecords.Add(new AttendanceRecord
                {
                    WorkerId = worker.Id,
                    Date = date.Date,
                    CheckInTime = checkIn,
                    CheckOutTime = checkOut,
                    HoursWorked = Math.Round(hours, 2),
                    Status = "Present",
                    Source = "Fingerprint",
                    RecordedById = supervisor?.Id
                });
                imported++;
            }
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Imported {imported} fingerprint attendance record(s).";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Worker")]
    public async Task<IActionResult> MyTasks()
    {
        var worker = await _userManager.GetUserAsync(User);
        var tasks = await _context.ProductionTasks
            .Include(t => t.Order)
            .Where(t => t.AssignedWorkerId == worker!.Id)
            .OrderByDescending(t => t.AssignedDate)
            .ToListAsync();

        return View(tasks);
    }

    [Authorize(Roles = "Worker,Supervisor,Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteTask(int taskId, int producedQuantity, int damagedRolls)
    {
        var task = await _context.ProductionTasks
            .Include(t => t.Order)
            .ThenInclude(o => o!.Items)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null) return NotFound();

        task.ProducedQuantity = producedQuantity;
        task.DamagedRolls = damagedRolls;
        task.Status = "Completed";
        task.CompletedDate = DateTime.UtcNow;

        // Automatically update order & finished product inventory after production
        if (task.Order != null)
        {
            task.Order.Status = "Completed";
            foreach (var item in task.Order.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += Math.Max(0, producedQuantity - damagedRolls);
                }
            }
        }

        await _context.SaveChangesAsync();

        var user = await _userManager.GetUserAsync(User);
        await _audit.LogAsync(user?.Id, user?.FullName ?? "Worker", "CompleteProduction", "ProductionTask", task.Id.ToString(), $"Produced {producedQuantity} rolls, Damaged {damagedRolls}");

        TempData["Success"] = "Production task completed and inventory updated.";
        return User.IsInRole("Worker") ? RedirectToAction(nameof(MyTasks)) : RedirectToAction(nameof(Index));
    }
}
