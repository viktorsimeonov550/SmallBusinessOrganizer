using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Data.Repositories;
using SmallBusinessOrganizer.Web.Infrastructure;
using SmallBusinessOrganizer.Web.Models;

namespace SmallBusinessOrganizer.Web.Controllers;

public class CategoriesController : AppController
{
    private readonly IRepository<Category> _categories;

    public CategoriesController(IRepository<Category> categories) => _categories = categories;

    public async Task<IActionResult> Index()
    {
        var cards = await _categories.Query()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryCard(c, c.Products.Count))
            .ToListAsync();
        return View(cards);
    }

    [Authorize(Policy = Policies.CatalogEdit)]
    public IActionResult Create() => View("Form", new CategoryFormViewModel());

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        await ValidateUniqueAsync(model);
        if (!ModelState.IsValid) return View("Form", model);

        await _categories.AddAsync(new Category { Name = model.Name.Trim(), Color = model.Color });
        await _categories.SaveChangesAsync();
        Success($"Категорията „{model.Name}“ е създадена.");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await _categories.GetByIdAsync(id);
        if (c == null) return NotFound();
        return View("Form", new CategoryFormViewModel { Id = c.Id, Name = c.Name, Color = c.Color });
    }

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        var c = await _categories.GetByIdAsync(id);
        if (c == null) return NotFound();
        model.Id = id;
        await ValidateUniqueAsync(model);
        if (!ModelState.IsValid) return View("Form", model);

        c.Name = model.Name.Trim();
        c.Color = model.Color;
        await _categories.SaveChangesAsync();
        Success("Категорията е обновена.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _categories.Query().Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();
        if (c.Products.Count > 0)
        {
            Failure($"Категорията има {c.Products.Count} артикула и не може да се изтрие.");
            return RedirectToAction(nameof(Index));
        }
        _categories.Remove(c);
        await _categories.SaveChangesAsync();
        Success("Категорията е изтрита.");
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUniqueAsync(CategoryFormViewModel model)
    {
        var name = (model.Name ?? string.Empty).Trim();
        if (await _categories.ExistsAsync(c => c.Name == name && c.Id != model.Id))
            ModelState.AddModelError(nameof(model.Name), "Вече има категория с това име.");
    }
}
