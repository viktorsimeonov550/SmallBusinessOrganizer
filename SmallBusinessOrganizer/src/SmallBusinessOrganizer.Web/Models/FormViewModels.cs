using System.ComponentModel.DataAnnotations;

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
