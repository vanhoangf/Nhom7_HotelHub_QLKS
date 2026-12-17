using HotelHub.Infrastructure;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

[SessionAuthorize]
public sealed class BookingsController(LinqXmlBookingService service) : Controller
{
    public IActionResult Index() => View(service.GetBookings());

    public IActionResult Detail(string id)
    {
        var vm = service.GetDetail(id);
        return vm is null ? NotFound() : View(vm);
    }

    [HttpGet]
    public IActionResult ByCustomer(string customerCode)
    {
        ViewBag.CustomerCode = customerCode;
        return View(service.AggregateByCustomer(customerCode));
    }
}
