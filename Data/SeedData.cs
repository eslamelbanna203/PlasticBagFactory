using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlasticBagsFactory.Models;

namespace PlasticBagsFactory.Data;

public static class SeedData
{
    public static readonly string[] Roles =
    {
        "Manager", "Accountant", "Supervisor", "Worker", "Customer", "Supplier"
    };

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.EnsureCreatedAsync();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Seed default users for each stakeholder role
        var manager = await EnsureUserAsync(userManager, "manager@factory.com", "Eslam Elbanna", "Manager", "Factory@123", "Tanta Industrial Zone", 0m);
        var accountant = await EnsureUserAsync(userManager, "accountant@factory.com", "Ahmed Hassan", "Accountant", "Factory@123", "Tanta, Egypt", 0m);
        var supervisor = await EnsureUserAsync(userManager, "supervisor@factory.com", "Mahmoud Ali", "Supervisor", "Factory@123", "Tanta, Egypt", 0m);
        var worker1 = await EnsureUserAsync(userManager, "worker1@factory.com", "Youssef Ibrahim", "Worker", "Factory@123", "Tanta, Egypt", 55m);
        var worker2 = await EnsureUserAsync(userManager, "worker2@factory.com", "Omar Adel", "Worker", "Factory@123", "Tanta, Egypt", 50m);
        var customer = await EnsureUserAsync(userManager, "customer@factory.com", "Mohammed Elsayad", "Customer", "Factory@123", "15 El-Galaa St, Tanta", 0m);
        var supplier = await EnsureUserAsync(userManager, "supplier@factory.com", "Delta Polymers Co.", "Supplier", "Factory@123", "10th of Ramadan City", 0m);

        if (!await context.Products.AnyAsync())
        {
            context.Products.AddRange(
                new Product
                {
                    SKU = "ROLL-2401",
                    Name = "HDPE Clear Plastic Roll (Small)",
                    ProductType = "HDPE",
                    Description = "Perfect for lightweight grocery items and food storage.",
                    Price = 45.00m,
                    StockQuantity = 540,
                    ReorderLevel = 50,
                    DefaultSize = "Small (25x35 cm)",
                    DefaultColor = "Transparent",
                    DefaultWeightKg = 1.0m
                },
                new Product
                {
                    SKU = "ROLL-2405",
                    Name = "LDPE Industrial Roll (Heavy Duty)",
                    ProductType = "LDPE",
                    Description = "Durable construction & industrial material packaging.",
                    Price = 120.00m,
                    StockQuantity = 24,
                    ReorderLevel = 30,
                    DefaultSize = "Large (60x90 cm)",
                    DefaultColor = "Black",
                    DefaultWeightKg = 5.0m
                },
                new Product
                {
                    SKU = "ROLL-2408",
                    Name = "Biodegradable Shopping Bag Roll",
                    ProductType = "Biodegradable",
                    Description = "Environmentally safe compostable material.",
                    Price = 65.50m,
                    StockQuantity = 0,
                    ReorderLevel = 30,
                    DefaultSize = "Medium (35x45 cm)",
                    DefaultColor = "Green / Eco",
                    DefaultWeightKg = 1.5m
                },
                new Product
                {
                    SKU = "ROLL-2412",
                    Name = "Heavy Duty Trash Rolls",
                    ProductType = "Trash Bags",
                    Description = "Black, leak-proof, 50 Gallon capacity.",
                    Price = 55.00m,
                    StockQuantity = 320,
                    ReorderLevel = 40,
                    DefaultSize = "XL (70x100 cm)",
                    DefaultColor = "Black",
                    DefaultWeightKg = 2.5m
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.RawMaterials.AnyAsync())
        {
            context.RawMaterials.AddRange(
                new RawMaterial { Name = "HDPE Virgin Granules", Unit = "kg", QuantityInStock = 1800m, MinimumThreshold = 500m, UnitPrice = 42.00m },
                new RawMaterial { Name = "LDPE Resin Pellets", Unit = "kg", QuantityInStock = 220m, MinimumThreshold = 300m, UnitPrice = 48.00m },
                new RawMaterial { Name = "Biodegradable Starch Masterbatch", Unit = "kg", QuantityInStock = 90m, MinimumThreshold = 150m, UnitPrice = 65.00m },
                new RawMaterial { Name = "Black Color Pigment", Unit = "kg", QuantityInStock = 140m, MinimumThreshold = 50m, UnitPrice = 95.00m }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.AttendanceRecords.AnyAsync())
        {
            var today = DateTime.Today;
            context.AttendanceRecords.AddRange(
                new AttendanceRecord
                {
                    WorkerId = worker1.Id,
                    Date = today.AddDays(-1),
                    CheckInTime = new TimeSpan(8, 0, 0),
                    CheckOutTime = new TimeSpan(16, 0, 0),
                    HoursWorked = 8m,
                    Status = "Present",
                    Source = "Fingerprint",
                    RecordedById = supervisor.Id
                },
                new AttendanceRecord
                {
                    WorkerId = worker2.Id,
                    Date = today.AddDays(-1),
                    CheckInTime = new TimeSpan(8, 15, 0),
                    CheckOutTime = new TimeSpan(16, 0, 0),
                    HoursWorked = 7.75m,
                    Status = "Late",
                    Source = "Fingerprint",
                    RecordedById = supervisor.Id
                }
            );
            await context.SaveChangesAsync();
        }
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string fullName,
        string role,
        string password,
        string address,
        decimal hourlyRate)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                RoleTitle = role,
                Address = address,
                HourlyRate = hourlyRate,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
        return user;
    }
}
