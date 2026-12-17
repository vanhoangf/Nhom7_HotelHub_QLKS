using HotelHub.Infrastructure;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

[SessionAuthorize(AppRoles.Admin)]
public sealed class ReportsController(ReportService service) : Controller
{
    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate()
    {
        var result = await service.GenerateRoomRevenueAsync();
        return View("Result", result);
    }
}
