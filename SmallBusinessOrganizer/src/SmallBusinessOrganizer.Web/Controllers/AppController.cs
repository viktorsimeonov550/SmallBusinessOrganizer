using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmallBusinessOrganizer.Web.Controllers;

/// <summary>Base controller for the signed-in part of the application.</summary>
[Authorize]
public abstract class AppController : Controller
{
    protected void Success(string message) => TempData["Toast.Success"] = message;

    protected void Failure(string message) => TempData["Toast.Error"] = message;
}
