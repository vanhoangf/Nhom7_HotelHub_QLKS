using HotelHub.Infrastructure;
using HotelHub.Models;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

[SessionAuthorize]
public sealed class RoomsController(RoomXmlService service) : Controller
{
    public IActionResult Index(string type = "All", string? q = null)
    {
        ViewBag.Types = service.GetTypes();
        ViewBag.Type = type;
        ViewBag.Query = q;
        var data = service.GetAll(type);
        if (!string.IsNullOrWhiteSpace(q))
            data = data.Where(x => x.MaPhong.Contains(q, StringComparison.OrdinalIgnoreCase)
                                || x.TenPhong.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        return View(data);
    }

    [HttpGet]
    [SessionAuthorize(AppRoles.Admin)]
    public IActionResult Create() => View(new RoomXmlModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(AppRoles.Admin)]
    public IActionResult Create(RoomXmlModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            service.Insert(model);
            TempData["Message"] = "Đã thêm phòng bằng XDocument.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    [SessionAuthorize(AppRoles.Admin)]
    public IActionResult Edit(string id)
    {
        var item = service.Find(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(AppRoles.Admin)]
    public IActionResult Edit(RoomXmlModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (!service.Update(model)) return NotFound();
        TempData["Message"] = "Đã cập nhật phòng trong phong.xml.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(AppRoles.Admin)]
    public IActionResult Delete(string id)
    {
        service.Delete(id);
        TempData["Message"] = "Đã xử lý yêu cầu xóa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(AppRoles.Admin)]
    public IActionResult Sort()
    {
        service.SortByCode();
        TempData["Message"] = "Đã sắp xếp phong.xml theo mã phòng.";
        return RedirectToAction(nameof(Index));
    }
}
