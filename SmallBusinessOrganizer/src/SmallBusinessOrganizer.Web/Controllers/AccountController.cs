using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmallBusinessOrganizer.Data.Entities;
using SmallBusinessOrganizer.Web.Models;

namespace SmallBusinessOrganizer.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<User> _signIn;
    private readonly UserManager<User> _users;

    public AccountController(SignInManager<User> signIn, UserManager<User> users)
    {
        _signIn = signIn;
        _users = users;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _users.FindByEmailAsync(model.Email.Trim());
        if (user != null && !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Профилът е деактивиран. Свържете се с администратор.");
            return View(model);
        }

        var result = user == null
            ? Microsoft.AspNetCore.Identity.SignInResult.Failed
            : await _signIn.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Профилът е временно заключен след няколко грешни опита. Опитайте след 5 минути."
            : "Грешен имейл или парола.");
        return View(model);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
