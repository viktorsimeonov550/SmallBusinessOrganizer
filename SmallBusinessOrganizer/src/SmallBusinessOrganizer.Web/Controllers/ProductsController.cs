using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Data.Repositories;
using SmallBusinessOrganizer.Services.Products;
using SmallBusinessOrganizer.Web.Infrastructure;
using SmallBusinessOrganizer.Web.Models;

namespace SmallBusinessOrganizer.Web.Controllers;

public class ProductsController : AppController
{
    private readonly IProductService _products;
    private readonly IRepository<Category> _categories;

    public ProductsController(IProductService products, IRepository<Category> categories)
    {
        _products = products;
        _categories = categories;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
        => View(new ProductIndexViewModel
        {
            Items = await _products.ListAsync(search, categoryId),
            Search = search,
            CategoryId = categoryId,
            Categories = await CategoryOptionsAsync(categoryId)
        });

    public async Task<IActionResult> Details(int id)
    {
        var product = await _products.GetAsync(id);
        return product == null ? NotFound() : View(product);
    }

    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Create()
        => View("Form", new ProductFormViewModel { Categories = await CategoryOptionsAsync(null) });

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _products.CreateAsync(ToInput(model));
            if (result.Succeeded)
            {
                Success($"Артикулът „{model.Name}“ е добавен.");
                return RedirectToAction(nameof(Details), new { id = result.Value });
            }
            ModelState.AddModelError(string.Empty, result.Error!);
        }
        model.Categories = await CategoryOptionsAsync(model.CategoryId);
        return View("Form", model);
    }

    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _products.GetAsync(id);
        if (p == null) return NotFound();
        return View("Form", new ProductFormViewModel
        {
            Id = p.Id, Sku = p.Sku, Name = p.Name, Description = p.Description, CategoryId = p.CategoryId, Unit = p.Unit,
            MinStockLevel = p.MinStockLevel, UnitPrice = p.UnitPrice, WeightKg = p.WeightKg, IsActive = p.IsActive,
            Categories = await CategoryOptionsAsync(p.CategoryId)
        });
    }

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _products.UpdateAsync(id, ToInput(model));
            if (result.Succeeded)
            {
                Success("Промените са запазени.");
                return RedirectToAction(nameof(Details), new { id });
            }
            ModelState.AddModelError(string.Empty, result.Error!);
        }
        model.Id = id;
        model.Categories = await CategoryOptionsAsync(model.CategoryId);
        return View("Form", model);
    }

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _products.DeleteAsync(id);
        if (result.Succeeded)
        {
            Success("Артикулът е изтрит.");
            return RedirectToAction(nameof(Index));
        }
        Failure(result.Error!);
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<IEnumerable<SelectListItem>> CategoryOptionsAsync(int? selected)
        => (await _categories.Query().OrderBy(c => c.Name).ToListAsync())
            .Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == selected));

    private static ProductInput ToInput(ProductFormViewModel m)
        => new(m.Sku, m.Name, m.Description, m.CategoryId, m.Unit, m.MinStockLevel, m.UnitPrice, m.WeightKg, m.IsActive);
}
