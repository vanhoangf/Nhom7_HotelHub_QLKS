using System.Globalization;
using System.Xml.Linq;
using HotelHub.Models;

namespace HotelHub.Services;

public sealed class LinqXmlBookingService
{
    private readonly string _dataDir;

    public LinqXmlBookingService(IWebHostEnvironment env)
    {
        _dataDir = Path.Combine(env.ContentRootPath, "Data");
    }

    private XDocument Load(string name) => XDocument.Load(Path.Combine(_dataDir, name));

    public List<BookingSummaryViewModel> GetBookings()
    {
        var customers = Load("khachhang.xml").Descendants("Khach");
        var rooms = Load("phong.xml").Descendants("Room");
        var bookings = Load("datphong.xml").Descendants("DatPhong");

        var query = from b in bookings
                    join c in customers on (string?)b.Attribute("MaKH") equals (string?)c.Attribute("MaKH")
                    join r in rooms on (string?)b.Attribute("MaPhong") equals (string?)r.Attribute("MaPhong")
                    orderby (string?)b.Attribute("MaDatPhong") descending
                    select new BookingSummaryViewModel
                    {
                        MaDatPhong = (string?)b.Attribute("MaDatPhong") ?? "",
                        MaKH = (string?)b.Attribute("MaKH") ?? "",
                        TenKhachHang = (string?)c.Attribute("HoTen") ?? "",
                        MaPhong = (string?)b.Attribute("MaPhong") ?? "",
                        TenPhong = (string?)r.Attribute("TenPhong") ?? "",
                        NgayNhan = ParseDate((string?)b.Attribute("NgayNhan")),
                        NgayTra = ParseDate((string?)b.Attribute("NgayTra")),
                        TrangThai = (string?)b.Attribute("TrangThai") ?? ""
                    };
        return query.ToList();
    }

    public BookingDetailViewModel? GetDetail(string orderNo)
    {
        var customers = Load("khachhang.xml").Descendants("Khach");
        var rooms = Load("phong.xml").Descendants("Room");
        var bookings = Load("datphong.xml").Descendants("DatPhong");
        var services = Load("dichvu.xml").Descendants("DichVu");
        var details = Load("chitietdichvu.xml").Descendants("ChiTiet");

        var master = (from b in bookings
                      join c in customers on (string?)b.Attribute("MaKH") equals (string?)c.Attribute("MaKH")
                      join r in rooms on (string?)b.Attribute("MaPhong") equals (string?)r.Attribute("MaPhong")
                      where (string?)b.Attribute("MaDatPhong") == orderNo
                      select new BookingDetailViewModel
                      {
                          MaDatPhong = orderNo,
                          MaKH = (string?)b.Attribute("MaKH") ?? "",
                          TenKhachHang = (string?)c.Attribute("HoTen") ?? "",
                          MaPhong = (string?)b.Attribute("MaPhong") ?? "",
                          TenPhong = (string?)r.Attribute("TenPhong") ?? "",
                          DonGiaPhong = ParseDecimal((string?)r.Attribute("GiaPhong")),
                          NgayNhan = ParseDate((string?)b.Attribute("NgayNhan")),
                          NgayTra = ParseDate((string?)b.Attribute("NgayTra"))
                      }).FirstOrDefault();

        if (master is null) return null;

        master.DichVu = (from d in details
                          join s in services on (string?)d.Attribute("MaDV") equals (string?)s.Attribute("MaDV")
                          where (string?)d.Attribute("MaDatPhong") == orderNo
                          orderby (string?)d.Attribute("MaDV")
                          select new ServiceLineViewModel
                          {
                              MaDV = (string?)d.Attribute("MaDV") ?? "",
                              TenDV = (string?)s.Attribute("TenDV") ?? "",
                              SoLuong = ParseInt((string?)d.Attribute("SoLuong")),
                              DonGia = ParseDecimal((string?)d.Attribute("DonGia"))
                          }).ToList();
        return master;
    }

    public List<ServiceAggregateViewModel> AggregateByCustomer(string customerCode)
    {
        var bookings = Load("datphong.xml").Descendants("DatPhong");
        var services = Load("dichvu.xml").Descendants("DichVu");
        var details = Load("chitietdichvu.xml").Descendants("ChiTiet");

        return (from b in bookings
                join d in details on (string?)b.Attribute("MaDatPhong") equals (string?)d.Attribute("MaDatPhong")
                join s in services on (string?)d.Attribute("MaDV") equals (string?)s.Attribute("MaDV")
                where (string?)b.Attribute("MaKH") == customerCode
                group new { d, s } by new
                {
                    MaDV = (string?)d.Attribute("MaDV") ?? "",
                    TenDV = (string?)s.Attribute("TenDV") ?? ""
                }
                into g
                select new ServiceAggregateViewModel
                {
                    MaDV = g.Key.MaDV,
                    TenDV = g.Key.TenDV,
                    SoLuong = g.Sum(x => ParseInt((string?)x.d.Attribute("SoLuong"))),
                    ThanhTien = g.Sum(x => ParseInt((string?)x.d.Attribute("SoLuong")) * ParseDecimal((string?)x.d.Attribute("DonGia")))
                }).ToList();
    }

    private static DateTime ParseDate(string? value) => DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : DateTime.MinValue;
    private static int ParseInt(string? value) => int.TryParse(value, out var n) ? n : 0;
    private static decimal ParseDecimal(string? value) => decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0;
}
