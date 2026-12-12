using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data;

namespace SmallBusinessOrganizer.Services.Products;

public record ProductListItem(
    int Id, string Sku, string Name, string Category, string CategoryColor, string Unit,
    int MinStockLevel, decimal UnitPrice, bool IsActive);

public interface IProductService
{
    Task<List<ProductListItem>> ListAsync(string? search = null, int? categoryId = null);
}

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _db;

    public ProductService(ApplicationDbContext db) => _db = db;

    public Task<List<ProductListItem>> ListAsync(string? search = null, int? categoryId = null)
    {
        var query = _db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(p => p.Name.Contains(s) || p.Sku.Contains(s));
        }
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);

        return query
            .OrderBy(p => p.Name)
            .Select(p => new ProductListItem(
                p.Id, p.Sku, p.Name, p.Category!.Name, p.Category.Color, p.Unit, p.MinStockLevel, p.UnitPrice, p.IsActive))
            .ToListAsync();
    }
}
