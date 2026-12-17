using System.Globalization;
using System.Xml.Linq;
using HotelHub.Infrastructure;
using HotelHub.Models;
using HotelHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Controllers;

[SessionAuthorize]
public sealed class SearchController(XmlCustomerService customers, RoomXmlService rooms, IWebHostEnvironment env) : Controller
{
    private readonly string _dataDir = Path.Combine(env.ContentRootPath, "Data");

    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Live(string q)
    {
        if (string.IsNullOrWhiteSpace(q)) return Json(Array.Empty<SearchResultViewModel>());
        var results = customers.Search(q).Concat(rooms.Search(q)).ToList();
        var doc = XDocument.Load(Path.Combine(_dataDir, "dichvu.xml"));
        results.AddRange(doc.Descendants("DichVu")
            .Where(x => ((string?)x.Attribute("MaDV") ?? "").Contains(q, StringComparison.OrdinalIgnoreCase)
                     || ((string?)x.Attribute("TenDV") ?? "").Contains(q, StringComparison.OrdinalIgnoreCase))
            .Take(10)
            .Select(x => new SearchResultViewModel
            {
                Type = "Dịch vụ",
                Code = (string?)x.Attribute("MaDV") ?? "",
                Title = (string?)x.Attribute("TenDV") ?? "",
                Detail = $"{decimal.Parse((string?)x.Attribute("DonGia") ?? "0", CultureInfo.InvariantCulture):N0} đ / {(string?)x.Attribute("DonViTinh")}" 
            }));
        return Json(results.Take(20));
    }
}
