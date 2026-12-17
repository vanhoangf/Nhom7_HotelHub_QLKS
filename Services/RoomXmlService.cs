using System.Globalization;
using System.Xml.Linq;
using HotelHub.Models;

namespace HotelHub.Services;

public sealed class RoomXmlService
{
    private readonly string _path;
    private readonly object _lock = new();

    public RoomXmlService(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "Data", "phong.xml");
    }

    private XDocument Open() => XDocument.Load(_path);

    public List<RoomXmlModel> GetAll(string? type = null)
    {
        lock (_lock)
        {
            var query = Open().Descendants("Room").Select(ToModel);
            if (!string.IsNullOrWhiteSpace(type) && type != "All")
                query = query.Where(x => x.LoaiPhong.Equals(type, StringComparison.OrdinalIgnoreCase));
            return query.ToList();
        }
    }

    public List<string> GetTypes() => GetAll().Select(x => x.LoaiPhong).Distinct().OrderBy(x => x).ToList();

    public RoomXmlModel? Find(string code) => GetAll().FirstOrDefault(x => x.MaPhong.Equals(code, StringComparison.OrdinalIgnoreCase));

    public void Insert(RoomXmlModel model)
    {
        lock (_lock)
        {
            var doc = Open();
            if (doc.Descendants("Room").Any(x => (string?)x.Attribute("MaPhong") == model.MaPhong))
                throw new InvalidOperationException("Mã phòng đã tồn tại.");
            doc.Root!.Add(ToElement(model));
            doc.Save(_path);
        }
    }

    public bool Update(RoomXmlModel model)
    {
        lock (_lock)
        {
            var doc = Open();
            var node = doc.Descendants("Room").FirstOrDefault(x => (string?)x.Attribute("MaPhong") == model.MaPhong);
            if (node is null) return false;
            node.SetAttributeValue("TenPhong", model.TenPhong);
            node.SetAttributeValue("LoaiPhong", model.LoaiPhong);
            node.SetAttributeValue("GiaPhong", model.GiaPhong.ToString(CultureInfo.InvariantCulture));
            node.SetAttributeValue("TrangThai", model.TrangThai);
            doc.Save(_path);
            return true;
        }
    }

    public bool Delete(string code)
    {
        lock (_lock)
        {
            var doc = Open();
            var node = doc.Descendants("Room").FirstOrDefault(x => (string?)x.Attribute("MaPhong") == code);
            if (node is null) return false;
            node.Remove();
            doc.Save(_path);
            return true;
        }
    }

    public void SortByCode()
    {
        lock (_lock)
        {
            var doc = Open();
            var sorted = doc.Descendants("Room")
                .OrderBy(x => (string?)x.Attribute("MaPhong"))
                .Select(x => new XElement(x))
                .ToList();
            doc.Root!.RemoveNodes();
            doc.Root.Add(sorted);
            doc.Save(_path);
        }
    }

    public IEnumerable<SearchResultViewModel> Search(string q)
    {
        var keyword = (q ?? "").Trim();
        if (keyword.Length == 0) return [];
        return GetAll()
            .Where(x => x.MaPhong.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                     || x.TenPhong.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                     || x.LoaiPhong.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .Take(10)
            .Select(x => new SearchResultViewModel
            {
                Type = "Phòng",
                Code = x.MaPhong,
                Title = x.TenPhong,
                Detail = $"{x.LoaiPhong} · {x.GiaPhong:N0} đ · {x.TrangThai}"
            });
    }

    private static RoomXmlModel ToModel(XElement e) => new()
    {
        MaPhong = (string?)e.Attribute("MaPhong") ?? "",
        TenPhong = (string?)e.Attribute("TenPhong") ?? "",
        LoaiPhong = (string?)e.Attribute("LoaiPhong") ?? "",
        GiaPhong = decimal.TryParse((string?)e.Attribute("GiaPhong"), NumberStyles.Any, CultureInfo.InvariantCulture, out var p) ? p : 0,
        TrangThai = (string?)e.Attribute("TrangThai") ?? ""
    };

    private static XElement ToElement(RoomXmlModel m) => new("Room",
        new XAttribute("MaPhong", m.MaPhong),
        new XAttribute("TenPhong", m.TenPhong),
        new XAttribute("LoaiPhong", m.LoaiPhong),
        new XAttribute("GiaPhong", m.GiaPhong.ToString(CultureInfo.InvariantCulture)),
        new XAttribute("TrangThai", m.TrangThai));
}
