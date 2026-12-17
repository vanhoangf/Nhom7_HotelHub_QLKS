using HotelHub.Models;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

public sealed class AccountController(HotelRepository repo) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        if (!string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var result = await repo.ValidateLoginAsync(model.Username, model.Password);
            if (!result.Ok)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(model);
            }

            HttpContext.Session.Clear();
            HttpContext.Session.SetString("Username", model.Username);
            HttpContext.Session.SetString("FullName", result.FullName);
            HttpContext.Session.SetString("Role", result.Role);

            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không kết nối được SQL Server: " + ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
            return RedirectToAction(nameof(Login));

        return View();
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
