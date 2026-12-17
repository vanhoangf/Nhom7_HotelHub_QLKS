using System.Xml;
using HotelHub.Models;

namespace HotelHub.Services;

public sealed class XmlCustomerService
{
    private readonly string _path;
    private readonly object _lock = new();

    public XmlCustomerService(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "Data", "khachhang.xml");
    }

    private XmlDocument Open()
    {
        var doc = new XmlDocument();
        doc.Load(_path);
        return doc;
    }

    public List<CustomerXmlModel> GetAll()
    {
        lock (_lock)
        {
            var doc = Open();
            return doc.GetElementsByTagName("Khach")
                .Cast<XmlElement>()
                .Select(ToModel)
                .OrderBy(x => x.MaKH)
                .ToList();
        }
    }

    public CustomerXmlModel? Find(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        lock (_lock)
        {
            var doc = Open();
            return doc.GetElementsByTagName("Khach")
                .Cast<XmlElement>()
                .Where(x => string.Equals(x.GetAttribute("MaKH"), code.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(ToModel)
                .FirstOrDefault();
        }
    }

    public void Insert(CustomerXmlModel model)
    {
        lock (_lock)
        {
            var doc = Open();
            var exists = doc.GetElementsByTagName("Khach").Cast<XmlElement>()
                .Any(x => string.Equals(x.GetAttribute("MaKH"), model.MaKH, StringComparison.OrdinalIgnoreCase));
            if (exists) throw new InvalidOperationException("Mã khách hàng đã tồn tại trong XML.");

            var node = doc.CreateElement("Khach");
            SetAttributes(node, model);
            doc.DocumentElement!.AppendChild(node);
            doc.Save(_path);
        }
    }

    public bool Update(CustomerXmlModel model)
    {
        lock (_lock)
        {
            var doc = Open();
            var node = doc.GetElementsByTagName("Khach").Cast<XmlElement>()
                .FirstOrDefault(x => string.Equals(x.GetAttribute("MaKH"), model.MaKH, StringComparison.OrdinalIgnoreCase));
            if (node is null) return false;
            SetAttributes(node, model);
            doc.Save(_path);
            return true;
        }
    }

    public bool Delete(string code)
    {
        lock (_lock)
        {
            var doc = Open();
            var node = doc.GetElementsByTagName("Khach").Cast<XmlElement>()
                .FirstOrDefault(x => string.Equals(x.GetAttribute("MaKH"), code, StringComparison.OrdinalIgnoreCase));
            if (node is null) return false;
            node.ParentNode!.RemoveChild(node);
            doc.Save(_path);
            return true;
        }
    }

    public IEnumerable<SearchResultViewModel> Search(string q)
    {
        var keyword = (q ?? "").Trim();
        if (keyword.Length == 0) return [];
        return GetAll()
            .Where(x => x.MaKH.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                     || x.HoTen.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                     || x.SDT.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .Take(10)
            .Select(x => new SearchResultViewModel
            {
                Type = "Khách hàng",
                Code = x.MaKH,
                Title = x.HoTen,
                Detail = $"{x.SDT} · {x.DiaChi}"
            });
    }

    private static CustomerXmlModel ToModel(XmlElement e) => new()
    {
        MaKH = e.GetAttribute("MaKH"),
        HoTen = e.GetAttribute("HoTen"),
        SDT = e.GetAttribute("SDT"),
        Email = e.GetAttribute("Email"),
        CCCD = e.GetAttribute("CCCD"),
        DiaChi = e.GetAttribute("DiaChi")
    };

    private static void SetAttributes(XmlElement e, CustomerXmlModel m)
    {
        e.SetAttribute("MaKH", m.MaKH.Trim());
        e.SetAttribute("HoTen", m.HoTen.Trim());
        e.SetAttribute("SDT", m.SDT?.Trim() ?? "");
        e.SetAttribute("Email", m.Email?.Trim() ?? "");
        e.SetAttribute("CCCD", m.CCCD?.Trim() ?? "");
        e.SetAttribute("DiaChi", m.DiaChi?.Trim() ?? "");
    }
}
