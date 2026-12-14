using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Data.Repositories;
using SmallBusinessOrganizer.Web.Infrastructure;
using SmallBusinessOrganizer.Web.Models;

namespace SmallBusinessOrganizer.Web.Controllers;

public class WarehousesController : AppController
{
    private readonly IRepository<Warehouse> _warehouses;

    public WarehousesController(IRepository<Warehouse> warehouses) => _warehouses = warehouses;

    public async Task<IActionResult> Index()
        => View(await _warehouses.Query()
            .Include(w => w.Locations)
            .OrderBy(w => w.Name)
            .AsNoTracking()
            .ToListAsync());

    [Authorize(Policy = Policies.CatalogEdit)]
    public IActionResult Create() => View("Form", new WarehouseFormViewModel());

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Create(WarehouseFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        await _warehouses.AddAsync(new Warehouse { Name = model.Name.Trim(), City = model.City.Trim(), Address = model.Address?.Trim() ?? string.Empty });
        await _warehouses.SaveChangesAsync();
        Success($"Складът „{model.Name}“ е създаден.");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Edit(int id)
    {
        var w = await _warehouses.GetByIdAsync(id);
        if (w == null) return NotFound();
        return View("Form", new WarehouseFormViewModel { Id = w.Id, Name = w.Name, City = w.City, Address = w.Address });
    }

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Edit(int id, WarehouseFormViewModel model)
    {
        var w = await _warehouses.GetByIdAsync(id);
        if (w == null) return NotFound();
        model.Id = id;
        if (!ModelState.IsValid) return View("Form", model);

        w.Name = model.Name.Trim();
        w.City = model.City.Trim();
        w.Address = model.Address?.Trim() ?? string.Empty;
        await _warehouses.SaveChangesAsync();
        Success("Складът е обновен.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> Delete(int id)
    {
        var w = await _warehouses.Query().Include(x => x.Locations).ThenInclude(l => l.StockLevels).FirstOrDefaultAsync(x => x.Id == id);
        if (w == null) return NotFound();
        if (w.Locations.SelectMany(l => l.StockLevels).Any())
        {
            Failure("Складът има наличности или история и не може да се изтрие.");
            return RedirectToAction(nameof(Index));
        }
        _warehouses.Remove(w);
        try
        {
            await _warehouses.SaveChangesAsync();
            Success("Складът е изтрит.");
        }
        catch (DbUpdateException)
        {
            Failure("Складът има движения в историята и не може да се изтрие.");
        }
        return RedirectToAction(nameof(Index));
    }
}
