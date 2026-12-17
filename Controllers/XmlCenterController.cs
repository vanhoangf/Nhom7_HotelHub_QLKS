using HotelHub.Infrastructure;
using HotelHub.Models;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

[SessionAuthorize(AppRoles.Admin)]
public sealed class XmlCenterController(HotelRepository repo, HtmlExportService html, SyncService sync) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string entity = "KhachHang")
    {
        var vm = new XmlCenterViewModel { Entity = entity };
        try { vm.Preview = await repo.PreviewAsync(entity); }
        catch (Exception ex) { vm.Error = ex.Message; }
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Export(string entity)
    {
        try { TempData["Message"] = $"Đã xuất {await repo.ExportEntityToXmlAsync(entity)} từ SQL Server."; }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index), new { entity });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExportAll()
    {
        try { TempData["Message"] = "Đã xuất: " + string.Join(", ", await repo.ExportAllAsync()); }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(string entity)
    {
        try { TempData["Message"] = $"Đã import/upsert {await repo.ImportEntityFromXmlAsync(entity)} bản ghi từ XML vào SQL Server."; }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index), new { entity });
    }

    public IActionResult ExportCustomerHtml() => Redirect(html.ExportCustomers());
    public IActionResult ExportServiceHtml() => Redirect(html.ExportServices());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncMySql()
    {
        var result = await sync.SyncServicesAsync();
        TempData[result.Error is null ? "Message" : "Error"] = result.Error
            ?? $"MySQL → {result.XmlFile} → SQL Server: {result.Exported} dòng, INSERT {result.Inserted}, UPDATE {result.Updated}.";
        return RedirectToAction(nameof(Index), new { entity = "DichVu" });
    }
}
