using Microsoft.AspNetCore.Mvc.Rendering;
using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Services.Products;

namespace SmallBusinessOrganizer.Web.Models;

public record CategoryCard(Category Category, int Products);

public class ProductIndexViewModel
{
    public List<ProductListItem> Items { get; init; } = new();
    public string? Search { get; init; }
    public int? CategoryId { get; init; }
    public IEnumerable<SelectListItem> Categories { get; init; } = Enumerable.Empty<SelectListItem>();
}

public class ErrorPageViewModel
{
    public int Code { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? RequestId { get; init; }
}
