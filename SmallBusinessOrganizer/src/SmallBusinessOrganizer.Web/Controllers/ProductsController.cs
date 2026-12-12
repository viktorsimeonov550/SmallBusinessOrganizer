using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Data.Repositories;
using SmallBusinessOrganizer.Services.Products;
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
            Categories = (await _categories.Query().OrderBy(c => c.Name).ToListAsync())
                .Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == categoryId))
        });
}
