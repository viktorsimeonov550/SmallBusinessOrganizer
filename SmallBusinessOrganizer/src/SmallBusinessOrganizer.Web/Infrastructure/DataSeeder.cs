using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data;
using SmallBusinessOrganizer.Data.Entities;

namespace SmallBusinessOrganizer.Web.Infrastructure;

/// <summary>
/// Creates the database, the roles and the users. When Seed:DemoData is true and the
/// database is empty, it also fills demo data. The demo data is the
/// catalogue: categories, products, warehouses and their locations.
/// Passwords are never stored in the repository: they come from user-secrets
/// (Seed:AdminPassword and Seed:DemoPassword).
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<int>>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<int>(role));
        }

        var userManager = sp.GetRequiredService<UserManager<User>>();
        var adminPassword = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            if (!await userManager.Users.AnyAsync())
                logger.LogWarning("Няма потребители. Задайте парола с: dotnet user-secrets set \"Seed:AdminPassword\" \"<парола>\"");
            return;
        }

        await EnsureUserAsync(userManager, config["Seed:AdminEmail"] ?? "admin@sbo.local", "Виктор Симеонов", Roles.Admin, adminPassword);
        var demoPassword = config["Seed:DemoPassword"];
        if (!string.IsNullOrWhiteSpace(demoPassword))
        {
            await EnsureUserAsync(userManager, "manager@sbo.local", "Петя Николова", Roles.Manager, demoPassword);
            await EnsureUserAsync(userManager, "worker@sbo.local", "Стефан Колев", Roles.WarehouseWorker, demoPassword);
            await EnsureUserAsync(userManager, "viewer@sbo.local", "Анна Маринова", Roles.Viewer, demoPassword);
        }

        if (config.GetValue("Seed:DemoData", false) && !await db.Products.AnyAsync())
        {
            logger.LogInformation("Зареждане на демо данни...");
            await SeedCatalogAsync(db);
        }
    }

    private static async Task<User> EnsureUserAsync(UserManager<User> users, string email, string name, string role, string password)
    {
        var user = await users.FindByEmailAsync(email);
        if (user == null)
        {
            user = new User { UserName = email, Email = email, FullName = name, EmailConfirmed = true, IsActive = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException("Неуспешно създаване на " + email + ": " + string.Join(" ", result.Errors.Select(e => e.Description)));
        }
        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);
        return user;
    }

    private static async Task SeedCatalogAsync(ApplicationDbContext db)
    {
        // Catalogue
        var categories = new[]
        {
            new Category { Name = "Електроника", Color = "#6366f1" },
            new Category { Name = "Дом и кухня", Color = "#f97316" },
            new Category { Name = "Канцеларски материали", Color = "#14b8a6" },
            new Category { Name = "Опаковъчни материали", Color = "#eab308" },
            new Category { Name = "Спорт и свободно време", Color = "#22c55e" },
            new Category { Name = "Козметика", Color = "#ec4899" },
        };
        db.Categories.AddRange(categories);

        var specs = new (string Sku, string Name, int Cat, string Unit, int Min, decimal Price, decimal Weight)[]
        {
            ("EL-001", "Безжични слушалки Pulse", 0, "бр.", 10, 59.90m, 0.25m),
            ("EL-002", "Смарт часовник Orbit", 0, "бр.", 8, 129.00m, 0.15m),
            ("EL-003", "Външна батерия 20 000 mAh", 0, "бр.", 15, 34.50m, 0.40m),
            ("EL-004", "USB-C кабел 2 м", 0, "бр.", 30, 9.90m, 0.05m),
            ("EL-005", "Bluetooth колонка Wave", 0, "бр.", 6, 74.00m, 0.60m),
            ("DK-001", "Керамична чаша 350 мл", 1, "бр.", 20, 8.50m, 0.35m),
            ("DK-002", "Комплект ножове, 5 бр.", 1, "к-т", 5, 45.00m, 1.20m),
            ("DK-003", "Френска преса 1 л", 1, "бр.", 6, 27.90m, 0.80m),
            ("DK-004", "Бамбукова дъска за рязане", 1, "бр.", 10, 16.40m, 0.90m),
            ("KM-001", "Тетрадка А5, 100 листа", 2, "бр.", 50, 2.20m, 0.20m),
            ("KM-002", "Химикалки, син цвят, 10 бр.", 2, "оп.", 25, 4.80m, 0.12m),
            ("KM-003", "Органайзер за бюро", 2, "бр.", 8, 19.90m, 0.70m),
            ("OP-001", "Кашон 30×20×15 см", 3, "бр.", 100, 0.85m, 0.15m),
            ("OP-002", "Въздушни възглавници, ролка", 3, "ролка", 10, 12.00m, 1.00m),
            ("OP-003", "Тиксо кафяво 48 мм", 3, "бр.", 40, 1.60m, 0.10m),
            ("SP-001", "Постелка за йога", 4, "бр.", 8, 32.00m, 1.10m),
            ("SP-002", "Бутилка за вода 750 мл", 4, "бр.", 15, 14.90m, 0.30m),
            ("SP-003", "Ластици за тренировка, к-т", 4, "к-т", 10, 18.50m, 0.40m),
            ("KZ-001", "Крем за ръце с алое", 5, "бр.", 20, 7.90m, 0.10m),
            ("KZ-002", "Ароматна свещ „Лавандула“", 5, "бр.", 12, 15.50m, 0.45m),
        };
        var products = specs.Select(s => new Product
        {
            Sku = s.Sku, Name = s.Name, Category = categories[s.Cat], Unit = s.Unit, MinStockLevel = s.Min,
            UnitPrice = s.Price, WeightKg = s.Weight, CreatedAt = DateTime.UtcNow,
            Description = "Демонстрационен артикул за складовата система."
        }).ToList();
        db.Products.AddRange(products);

        var sofia = new Warehouse { Name = "Централен склад", City = "София", Address = "бул. Ботевградско шосе 247" };
        var plovdiv = new Warehouse { Name = "Склад Пловдив", City = "Пловдив", Address = "ул. Кукленско шосе 17" };
        foreach (var (w, prefix) in new[] { (sofia, "SOF"), (plovdiv, "PLV") })
        {
            foreach (var code in prefix == "SOF" ? new[] { "A01", "A02", "B01", "B02" } : new[] { "A01", "A02" })
                w.Locations.Add(new Location { Code = $"{prefix}-{code}", Description = $"Стелаж {code[0]}, рафт {code[1..]}" });
        }
        db.Warehouses.AddRange(sofia, plovdiv);
        await db.SaveChangesAsync();
    }
}
