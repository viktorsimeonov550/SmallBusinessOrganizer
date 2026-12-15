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

    private readonly IRepository<Location> _locations;

    public WarehousesController(IRepository<Warehouse> warehouses, IRepository<Location> locations)
    {
        _warehouses = warehouses;
        _locations = locations;
    }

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
        Success($"Складът „{model.Name}“ е създаден. Добавете локации в него.");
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

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> AddLocation(LocationFormViewModel model)
    {
        var code = (model.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (!ModelState.IsValid)
            Failure(ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage);
        else if (!await _warehouses.ExistsAsync(w => w.Id == model.WarehouseId))
            Failure("Складът не съществува.");
        else if (await _locations.ExistsAsync(l => l.Code == code))
            Failure($"Вече има локация с код {code}.");
        else
        {
            await _locations.AddAsync(new Location { WarehouseId = model.WarehouseId, Code = code, Description = model.Description?.Trim() });
            await _locations.SaveChangesAsync();
            Success($"Локацията {code} е добавена.");
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = Policies.CatalogEdit)]
    public async Task<IActionResult> DeleteLocation(int id)
    {
        var location = await _locations.Query().Include(l => l.StockLevels).FirstOrDefaultAsync(l => l.Id == id);
        if (location == null) return NotFound();
        if (location.StockLevels.Any(s => s.Quantity > 0))
        {
            Failure("Локацията има наличност. Първо прехвърлете стоката.");
            return RedirectToAction(nameof(Index));
        }
        _locations.Remove(location);
        try
        {
            await _locations.SaveChangesAsync();
            Success($"Локацията {location.Code} е изтрита.");
        }
        catch (DbUpdateException)
        {
            Failure("Локацията участва в историята на движенията и не може да се изтрие.");
        }
        return RedirectToAction(nameof(Index));
    }
}
