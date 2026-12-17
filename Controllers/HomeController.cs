using HotelHub.Infrastructure;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

public sealed class HomeController(HotelRepository repo) : Controller
{
    [SessionAuthorize]
    public async Task<IActionResult> Index() => View(await repo.GetDashboardAsync());

    public IActionResult Error() => View();
}
