using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmallBusinessOrganizer.Web.Models;

namespace SmallBusinessOrganizer.Web.Controllers;

/// <summary>Custom error pages: 404 (not found), 403 (no access) and 500 (server error).</summary>
[AllowAnonymous]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[Route("Error")]
public class ErrorController : Controller
{
    [Route("{code:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Index(int code)
    {
        Response.StatusCode = code;
        var (title, message) = code switch
        {
            404 => ("Страницата не е намерена", "Страницата, която търсите, не съществува или е преместена."),
            403 => ("Нямате достъп", "Вашата роля няма права за тази страница. Ако смятате, че е грешка, свържете се с администратор."),
            _ => ("Нещо се обърка", "Възникна неочаквана грешка. Опитайте отново след малко.")
        };
        var model = new ErrorPageViewModel
        {
            Code = code, Title = title, Message = message,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };
        return View(code is 404 or 403 ? "NotFound" : "ServerError", model);
    }
}
