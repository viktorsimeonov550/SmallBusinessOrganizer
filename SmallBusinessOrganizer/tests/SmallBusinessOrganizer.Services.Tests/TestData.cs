using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data;
using SmallBusinessOrganizer.Data.Entities;

namespace SmallBusinessOrganizer.Services.Tests;

/// <summary>Creates an isolated in-memory database with a small catalogue for every test.</summary>
public sealed class TestData : IDisposable
{
    public ApplicationDbContext Db { get; }
    public User User { get; }
    public Category Electronics { get; }
    public Category Packing { get; }
    public Product Mouse { get; }
    public Product Box { get; }
    public Location A1 { get; }

    public TestData()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("sbo-tests-" + Guid.NewGuid())
            .Options;
        Db = new ApplicationDbContext(options);

        User = new User { UserName = "test@sbo.local", Email = "test@sbo.local", FullName = "Тест Тестов" };
        Electronics = new Category { Name = "Електроника", Color = "#6366f1" };
        Packing = new Category { Name = "Опаковъчни материали", Color = "#eab308" };
        Mouse = new Product { Sku = "EL-001", Name = "Безжична мишка", Category = Electronics, Unit = "бр.", MinStockLevel = 5, UnitPrice = 25m, WeightKg = 0.2m };
        Box = new Product { Sku = "OP-001", Name = "Кашон", Category = Packing, Unit = "бр.", MinStockLevel = 50, UnitPrice = 1.5m, WeightKg = 0.4m };
        var warehouse = new Warehouse { Name = "Централен склад", City = "София", Address = "ул. Тестова 1" };
        A1 = new Location { Warehouse = warehouse, Code = "SOF-A01" };

        Db.AddRange(User, Electronics, Packing, Mouse, Box, warehouse, A1);
        Db.SaveChanges();
    }

    public void Dispose() => Db.Dispose();
}
