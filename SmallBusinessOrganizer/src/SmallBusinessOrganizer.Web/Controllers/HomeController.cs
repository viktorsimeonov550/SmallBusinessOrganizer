using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmallBusinessOrganizer.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        // there is no dashboard yet: signed-in users start from the catalogue
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Products");
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
