using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SmallBusinessOrganizer.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    [Display(Name = "Имейл")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете парола.")]
    [DataType(DataType.Password)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Запомни ме")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class CategoryFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Името трябва да е между {2} и {1} символа.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Изберете цвят.")]
    [RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Цветът трябва да е във формат #RRGGBB.")]
    [Display(Name = "Цвят")]
    public string Color { get; set; } = "#f97316";
}

public class ProductFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Кодът (SKU) е задължителен.")]
    [StringLength(30, ErrorMessage = "Кодът е до {1} символа.")]
    [RegularExpression(@"^[A-Za-z0-9\-_.]+$", ErrorMessage = "Кодът може да съдържа само латински букви, цифри, „-“, „_“ и „.“.")]
    [Display(Name = "Код (SKU)")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Името трябва да е между {2} и {1} символа.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Описанието е до {1} символа.")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Изберете категория.")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Мерната единица е задължителна.")]
    [StringLength(10, ErrorMessage = "Мерната единица е до {1} символа.")]
    [Display(Name = "Мерна единица")]
    public string Unit { get; set; } = "бр.";

    [Range(0, 1_000_000, ErrorMessage = "Минималното количество трябва да е между {1} и {2}.")]
    [Display(Name = "Минимално количество")]
    public int MinStockLevel { get; set; }

    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Цената трябва да е между {1} и {2} €.")]
    [Display(Name = "Цена (€)")]
    public decimal UnitPrice { get; set; }

    [Range(typeof(decimal), "0", "1000", ErrorMessage = "Теглото трябва да е между {1} и {2} кг.")]
    [Display(Name = "Тегло (кг)")]
    public decimal WeightKg { get; set; }

    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;

    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class WarehouseFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Името трябва да е между {2} и {1} символа.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Градът е задължителен.")]
    [StringLength(60, ErrorMessage = "Градът е до {1} символа.")]
    [Display(Name = "Град")]
    public string City { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Адресът е до {1} символа.")]
    [Display(Name = "Адрес")]
    public string? Address { get; set; }
}

public class LocationFormViewModel
{
    public int WarehouseId { get; set; }

    [Required(ErrorMessage = "Кодът на локацията е задължителен.")]
    [StringLength(20, ErrorMessage = "Кодът е до {1} символа.")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Кодът може да съдържа само латински букви, цифри и „-“.")]
    [Display(Name = "Код")]
    public string Code { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }
}
