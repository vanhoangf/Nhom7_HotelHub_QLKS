using System.Globalization;
using System.Xml.Linq;
using System.Xml.Xsl;
using HotelHub.Models;

namespace HotelHub.Services;

public sealed class ReportService
{
    private readonly HotelRepository _repo;
    private readonly string _dataDir;
    private readonly string _outputDir;

    public ReportService(HotelRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _dataDir = Path.Combine(env.ContentRootPath, "Data");
        _outputDir = Path.Combine(env.WebRootPath, "generated");
        Directory.CreateDirectory(_outputDir);
    }

    public async Task<ReportResultViewModel> GenerateRoomRevenueAsync()
    {
        var result = new ReportResultViewModel();
        try
        {
            var data = await _repo.GetRoomRevenueAsync();
            var groups = data.GroupBy(x => new { x.MaPhong, x.TenPhong, x.LoaiPhong }).ToList();
            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("BaoCaoPhong",
                    new XAttribute("NgayXuat", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
                    new XAttribute("DonVi", "HotelHub XML - Quản lý khách sạn"),
                    groups.Select(g =>
                        new XElement("Phong",
                            new XAttribute("MaPhong", g.Key.MaPhong),
                            new XElement("TenPhong", g.Key.TenPhong),
                            new XElement("LoaiPhong", g.Key.LoaiPhong),
                            new XElement("DanhSachDatPhong",
                                g.Select(x => new XElement("DatPhong",
                                    new XAttribute("MaDatPhong", x.MaDatPhong),
                                    new XElement("KhachHang", x.TenKhachHang),
                                    new XElement("NgayNhan", x.NgayNhan.ToString("dd/MM/yyyy")),
                                    new XElement("NgayTra", x.NgayTra.ToString("dd/MM/yyyy")),
                                    new XElement("SoDem", x.SoDem),
                                    new XElement("TienPhong", x.TienPhong.ToString("0", CultureInfo.InvariantCulture)),
                                    new XElement("TienDichVu", x.TienDichVu.ToString("0", CultureInfo.InvariantCulture)),
                                    new XElement("ThanhTien", x.ThanhTien.ToString("0", CultureInfo.InvariantCulture))))),
                            new XElement("TongDoanhThuPhong", g.Sum(x => x.ThanhTien).ToString("0", CultureInfo.InvariantCulture))))));

            var xmlPath = Path.Combine(_dataDir, "BaoCaoPhong.xml");
            var xsltPath = Path.Combine(_dataDir, "BaoCaoTemplate.xslt");
            var htmlPath = Path.Combine(_outputDir, "BaoCaoPhong.html");
            doc.Save(xmlPath);

            var transform = new XslCompiledTransform();
            transform.Load(xsltPath);
            transform.Transform(xmlPath, htmlPath);

            result.XmlFile = "Data/BaoCaoPhong.xml";
            result.HtmlFile = "/generated/BaoCaoPhong.html";
            result.RoomCount = groups.Count;
        }
        catch (Exception ex)
        {
            result.Error = ex.Message;
        }
        return result;
    }
}
