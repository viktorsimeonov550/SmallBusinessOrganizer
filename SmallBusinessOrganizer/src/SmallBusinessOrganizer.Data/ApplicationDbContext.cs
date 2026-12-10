using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data.Entities;

namespace SmallBusinessOrganizer.Data;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<StockLevel> StockLevels => Set<StockLevel>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>().Property(u => u.FullName).HasMaxLength(100);

        builder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(60).IsRequired();
            e.Property(c => c.Color).HasMaxLength(9);
            e.HasIndex(c => c.Name).IsUnique();
        });

        builder.Entity<Product>(e =>
        {
            e.Property(p => p.Sku).HasMaxLength(30).IsRequired();
            e.Property(p => p.Name).HasMaxLength(120).IsRequired();
            e.Property(p => p.Description).HasMaxLength(1000);
            e.Property(p => p.Unit).HasMaxLength(10);
            e.Property(p => p.UnitPrice).HasPrecision(18, 2);
            e.Property(p => p.WeightKg).HasPrecision(10, 3);
            e.HasIndex(p => p.Sku).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Product_MinStock", "[MinStockLevel] >= 0");
                t.HasCheckConstraint("CK_Product_Price", "[UnitPrice] >= 0");
            });
        });

        builder.Entity<Warehouse>(e =>
        {
            e.Property(w => w.Name).HasMaxLength(80).IsRequired();
            e.Property(w => w.City).HasMaxLength(60);
            e.Property(w => w.Address).HasMaxLength(200);
        });

        builder.Entity<Location>(e =>
        {
            e.Property(l => l.Code).HasMaxLength(20).IsRequired();
            e.Property(l => l.Description).HasMaxLength(200);
            e.HasIndex(l => l.Code).IsUnique();
            e.HasOne(l => l.Warehouse).WithMany(w => w.Locations).HasForeignKey(l => l.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<StockLevel>(e =>
        {
            e.HasKey(s => new { s.ProductId, s.LocationId });
            e.ToTable(t => t.HasCheckConstraint("CK_StockLevel_Quantity", "[Quantity] >= 0"));
        });

        builder.Entity<StockMovement>(e =>
        {
            e.Property(m => m.Reason).HasMaxLength(200);
            e.ToTable(t => t.HasCheckConstraint("CK_StockMovement_Quantity", "[Quantity] > 0"));
            e.HasOne(m => m.FromLocation).WithMany().HasForeignKey(m => m.FromLocationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.ToLocation).WithMany().HasForeignKey(m => m.ToLocationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.User).WithMany(u => u.StockMovements).HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(m => m.CreatedAt);
        });

        builder.Entity<Supplier>(e =>
        {
            e.Property(s => s.Name).HasMaxLength(120).IsRequired();
            e.Property(s => s.Email).HasMaxLength(120);
            e.Property(s => s.Phone).HasMaxLength(30);
            e.Property(s => s.ContactPerson).HasMaxLength(100);
        });

        builder.Entity<Customer>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(120).IsRequired();
            e.Property(c => c.Email).HasMaxLength(120);
            e.Property(c => c.Phone).HasMaxLength(30);
            e.Property(c => c.City).HasMaxLength(60);
            e.Property(c => c.Address).HasMaxLength(200);
        });

        builder.Entity<PurchaseOrder>(e =>
        {
            e.Property(o => o.Number).HasMaxLength(20).IsRequired();
            e.Property(o => o.Note).HasMaxLength(500);
            e.HasIndex(o => o.Number).IsUnique();
            e.Ignore(o => o.Total);
            e.HasMany(o => o.Items).WithOne(i => i.PurchaseOrder!).HasForeignKey(i => i.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<PurchaseOrderItem>(e =>
        {
            e.Property(i => i.UnitCost).HasPrecision(18, 2);
            e.ToTable(t => t.HasCheckConstraint("CK_PurchaseOrderItem_Quantity", "[Quantity] > 0"));
        });

        builder.Entity<SalesOrder>(e =>
        {
            e.Property(o => o.Number).HasMaxLength(20).IsRequired();
            e.Property(o => o.ShippingCity).HasMaxLength(60);
            e.Property(o => o.ShippingAddress).HasMaxLength(200);
            e.Property(o => o.Note).HasMaxLength(500);
            e.HasIndex(o => o.Number).IsUnique();
            e.Ignore(o => o.Total);
            e.HasMany(o => o.Items).WithOne(i => i.SalesOrder!).HasForeignKey(i => i.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<SalesOrderItem>(e =>
        {
            e.Property(i => i.UnitPrice).HasPrecision(18, 2);
            e.ToTable(t => t.HasCheckConstraint("CK_SalesOrderItem_Quantity", "[Quantity] > 0"));
        });

        // Avoid SQL Server multiple cascade paths: every relation between our own
        // entities that was not configured above is restricted.
        var cascadeAllowed = new[] { typeof(PurchaseOrderItem), typeof(SalesOrderItem), typeof(Location) };
        foreach (var fk in builder.Model.GetEntityTypes()
                     .Where(t => t.ClrType.Namespace == typeof(Product).Namespace && !cascadeAllowed.Contains(t.ClrType))
                     .SelectMany(t => t.GetForeignKeys()))
        {
            if (fk.DeleteBehavior == DeleteBehavior.Cascade)
                fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
