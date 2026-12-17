using HotelHub.Infrastructure;
using HotelHub.Models;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

[SessionAuthorize]
public sealed class CustomersController(XmlCustomerService service) : Controller
{
    public IActionResult Index(string? q)
    {
        var data = service.GetAll();
        if (!string.IsNullOrWhiteSpace(q))
            data = data.Where(x => x.MaKH.Contains(q, StringComparison.OrdinalIgnoreCase)
                                || x.HoTen.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.Query = q;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create() => View(new CustomerXmlModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CustomerXmlModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            service.Insert(model);
            TempData["Message"] = "Đã thêm khách hàng vào khachhang.xml.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Edit(string id)
    {
        var item = service.Find(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(CustomerXmlModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (!service.Update(model)) return NotFound();
        TempData["Message"] = "Đã cập nhật khách hàng trong XML.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(AppRoles.Admin)]
    public IActionResult Delete(string id)
    {
        TempData["Message"] = service.Delete(id)
            ? "Đã xóa khách hàng khỏi XML."
            : "Không tìm thấy khách hàng.";
        return RedirectToAction(nameof(Index));
    }
}
