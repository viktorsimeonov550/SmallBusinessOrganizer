using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data;
using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Services.Common;

namespace SmallBusinessOrganizer.Services.Products;

public record ProductListItem(
    int Id, string Sku, string Name, string Category, string CategoryColor, string Unit,
    int MinStockLevel, decimal UnitPrice, bool IsActive);

public record ProductInput(
    string Sku, string Name, string? Description, int CategoryId, string Unit,
    int MinStockLevel, decimal UnitPrice, decimal WeightKg, bool IsActive);

public interface IProductService
{
    Task<List<ProductListItem>> ListAsync(string? search = null, int? categoryId = null);
    Task<Product?> GetAsync(int id);
    Task<ServiceResult<int>> CreateAsync(ProductInput input);
    Task<ServiceResult> UpdateAsync(int id, ProductInput input);
    Task<ServiceResult> DeleteAsync(int id);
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

    public Task<Product?> GetAsync(int id) => _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<ServiceResult<int>> CreateAsync(ProductInput input)
    {
        var check = await ValidateAsync(input, null);
        if (!check.Succeeded) return ServiceResult<int>.Fail(check.Error!);

        var product = new Product { CreatedAt = DateTime.UtcNow };
        Apply(product, input);
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return ServiceResult<int>.Ok(product.Id);
    }

    public async Task<ServiceResult> UpdateAsync(int id, ProductInput input)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return ServiceResult.Fail("Артикулът не е намерен.");

        var check = await ValidateAsync(input, id);
        if (!check.Succeeded) return check;

        Apply(product, input);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return ServiceResult.Fail("Артикулът не е намерен.");

        var used = await _db.StockMovements.AnyAsync(m => m.ProductId == id)
                   || await _db.SalesOrderItems.AnyAsync(i => i.ProductId == id)
                   || await _db.PurchaseOrderItems.AnyAsync(i => i.ProductId == id);
        if (used)
            return ServiceResult.Fail("Артикулът има движения или поръчки и не може да се изтрие. Можете да го деактивирате.");

        var levels = await _db.StockLevels.Where(l => l.ProductId == id).ToListAsync();
        _db.StockLevels.RemoveRange(levels);
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private async Task<ServiceResult> ValidateAsync(ProductInput input, int? currentId)
    {
        var sku = (input.Sku ?? string.Empty).Trim().ToUpperInvariant();
        if (sku.Length == 0) return ServiceResult.Fail("Кодът (SKU) е задължителен.");
        if (string.IsNullOrWhiteSpace(input.Name)) return ServiceResult.Fail("Името е задължително.");
        if (input.MinStockLevel < 0) return ServiceResult.Fail("Минималното количество не може да е отрицателно.");
        if (input.UnitPrice < 0) return ServiceResult.Fail("Цената не може да е отрицателна.");
        if (!await _db.Categories.AnyAsync(c => c.Id == input.CategoryId)) return ServiceResult.Fail("Изберете категория.");
        if (await _db.Products.AnyAsync(p => p.Sku == sku && p.Id != currentId))
            return ServiceResult.Fail($"Вече има артикул с код {sku}.");
        return ServiceResult.Ok();
    }

    private static void Apply(Product product, ProductInput input)
    {
        product.Sku = input.Sku.Trim().ToUpperInvariant();
        product.Name = input.Name.Trim();
        product.Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();
        product.CategoryId = input.CategoryId;
        product.Unit = string.IsNullOrWhiteSpace(input.Unit) ? "бр." : input.Unit.Trim();
        product.MinStockLevel = input.MinStockLevel;
        product.UnitPrice = input.UnitPrice;
        product.WeightKg = input.WeightKg;
        product.IsActive = input.IsActive;
    }
}
