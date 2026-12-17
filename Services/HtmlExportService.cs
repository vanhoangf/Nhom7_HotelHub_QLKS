using System.Xml.Linq;

namespace HotelHub.Services;

public sealed class HtmlExportService
{
    private readonly string _dataDir;
    private readonly string _outputDir;

    public HtmlExportService(IWebHostEnvironment env)
    {
        _dataDir = Path.Combine(env.ContentRootPath, "Data");
        _outputDir = Path.Combine(env.WebRootPath, "generated");
        Directory.CreateDirectory(_outputDir);
    }

    public string ExportCustomers()
    {
        var doc = XDocument.Load(Path.Combine(_dataDir, "khachhang.xml"));
        var rows = doc.Descendants("Khach");
        var html = BuildHtml("Danh sách khách hàng",
            ["Mã KH", "Họ tên", "SĐT", "Email", "Địa chỉ"],
            rows.Select(x => new[]
            {
                (string?)x.Attribute("MaKH") ?? "",
                (string?)x.Attribute("HoTen") ?? "",
                (string?)x.Attribute("SDT") ?? "",
                (string?)x.Attribute("Email") ?? "",
                (string?)x.Attribute("DiaChi") ?? ""
            }));
        var path = Path.Combine(_outputDir, "DanhSachKhachHang.html");
        html.Save(path);
        return "/generated/DanhSachKhachHang.html";
    }

    public string ExportServices()
    {
        var doc = XDocument.Load(Path.Combine(_dataDir, "dichvu.xml"));
        var rows = doc.Descendants("DichVu");
        var html = BuildHtml("Danh sách dịch vụ",
            ["Mã DV", "Tên dịch vụ", "Đơn giá", "Đơn vị tính", "Trạng thái"],
            rows.Select(x => new[]
            {
                (string?)x.Attribute("MaDV") ?? "",
                (string?)x.Attribute("TenDV") ?? "",
                (string?)x.Attribute("DonGia") ?? "",
                (string?)x.Attribute("DonViTinh") ?? "",
                (string?)x.Attribute("TrangThai") ?? ""
            }));
        var path = Path.Combine(_outputDir, "DanhSachDichVu.html");
        html.Save(path);
        return "/generated/DanhSachDichVu.html";
    }

    private static XDocument BuildHtml(string title, string[] headers, IEnumerable<string[]> rows)
    {
        return new XDocument(
            new XElement("html",
                new XElement("head",
                    new XElement("meta", new XAttribute("charset", "utf-8")),
                    new XElement("title", title),
                    new XElement("style",
                        "body{font-family:Arial;background:#f4f7fb;padding:32px;color:#172033}h1{color:#153e75}table{width:100%;border-collapse:collapse;background:white;box-shadow:0 8px 24px #0001}th,td{border:1px solid #dce4ee;padding:10px;text-align:left}th{background:#153e75;color:white}tr:nth-child(even){background:#f8fafc}")),
                new XElement("body",
                    new XElement("h1", "HotelHub XML - " + title),
                    new XElement("p", "Xuất lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
                    new XElement("table",
                        new XElement("tr", headers.Select(h => new XElement("th", h))),
                        rows.Select(r => new XElement("tr", r.Select(c => new XElement("td", c))))))));
    }
}
