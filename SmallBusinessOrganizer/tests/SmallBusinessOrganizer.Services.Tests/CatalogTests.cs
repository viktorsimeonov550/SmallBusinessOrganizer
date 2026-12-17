using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Services.Products;

namespace SmallBusinessOrganizer.Services.Tests;

public class CatalogTests : IDisposable
{
    private readonly TestData _t = new();
    private readonly ProductService _products;

    public CatalogTests() => _products = new ProductService(_t.Db);

    public void Dispose() => _t.Dispose();

    private ProductInput Input(string sku, string name = "Нов артикул") =>
        new(sku, name, null, _t.Electronics.Id, "бр.", 1, 10m, 0.1m, true);

    [Fact]
    public async Task Create_WithDuplicateSku_Fails()
    {
        var result = await _products.CreateAsync(Input("el-001"));
        Assert.False(result.Succeeded);
        Assert.Contains("EL-001", result.Error);
    }

    [Fact]
    public async Task Create_UppercasesAndTrimsSku()
    {
        var result = await _products.CreateAsync(Input("  kb-77 ", "Клавиатура"));
        Assert.True(result.Succeeded);
        Assert.Equal("KB-77", (await _products.GetAsync(result.Value))!.Sku);
    }

    [Fact]
    public async Task Create_WithUnknownCategory_Fails()
    {
        var result = await _products.CreateAsync(Input("KB-1") with { CategoryId = 9999 });
        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Update_ToSkuOfAnotherProduct_Fails()
    {
        var result = await _products.UpdateAsync(_t.Box.Id, Input("EL-001"));
        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Update_KeepingItsOwnSku_Succeeds()
    {
        var result = await _products.UpdateAsync(_t.Mouse.Id, Input("EL-001", "Мишка 2"));
        Assert.True(result.Succeeded);
        Assert.Equal("Мишка 2", (await _products.GetAsync(_t.Mouse.Id))!.Name);
    }

    [Fact]
    public async Task List_SearchMatchesNameOrSku()
    {
        Assert.Single(await _products.ListAsync(search: "мишка"));
        Assert.Single(await _products.ListAsync(search: "OP-0"));
        Assert.Empty(await _products.ListAsync(search: "няма такъв"));
    }

    [Fact]
    public async Task List_FiltersByCategory()
    {
        var list = await _products.ListAsync(categoryId: _t.Packing.Id);
        Assert.Equal(_t.Box.Id, Assert.Single(list).Id);
    }

    [Fact]
    public async Task Delete_ProductWithMovements_Fails()
    {
        _t.Db.StockMovements.Add(new StockMovement
        {
            ProductId = _t.Mouse.Id, ToLocationId = _t.A1.Id, Quantity = 3,
            Type = StockMovementType.Receive, Reason = "Тест", UserId = _t.User.Id
        });
        await _t.Db.SaveChangesAsync();

        Assert.False((await _products.DeleteAsync(_t.Mouse.Id)).Succeeded);
        Assert.NotNull(await _products.GetAsync(_t.Mouse.Id));
    }

    [Fact]
    public async Task Delete_UnusedProduct_Succeeds()
    {
        Assert.True((await _products.DeleteAsync(_t.Box.Id)).Succeeded);
        Assert.Null(await _products.GetAsync(_t.Box.Id));
    }
}
