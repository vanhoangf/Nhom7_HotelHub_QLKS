using System.ComponentModel.DataAnnotations;

namespace HotelHub.Models;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public sealed class CustomerXmlModel
{
    [Required] public string MaKH { get; set; } = "";
    [Required] public string HoTen { get; set; } = "";
    public string SDT { get; set; } = "";
    public string Email { get; set; } = "";
    public string CCCD { get; set; } = "";
    public string DiaChi { get; set; } = "";
}

public sealed class RoomXmlModel
{
    [Required] public string MaPhong { get; set; } = "";
    [Required] public string TenPhong { get; set; } = "";
    [Required] public string LoaiPhong { get; set; } = "";
    [Range(0, double.MaxValue)] public decimal GiaPhong { get; set; }
    public string TrangThai { get; set; } = "Trống";
}

public sealed class DashboardViewModel
{
    public int Customers { get; set; }
    public int Rooms { get; set; }
    public int Services { get; set; }
    public int Bookings { get; set; }
    public string? DatabaseError { get; set; }
}

public sealed class BookingSummaryViewModel
{
    public string MaDatPhong { get; set; } = "";
    public string MaKH { get; set; } = "";
    public string TenKhachHang { get; set; } = "";
    public string MaPhong { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public DateTime NgayNhan { get; set; }
    public DateTime NgayTra { get; set; }
    public string TrangThai { get; set; } = "";
}

public sealed class ServiceLineViewModel
{
    public string MaDV { get; set; } = "";
    public string TenDV { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}

public sealed class BookingDetailViewModel
{
    public string MaDatPhong { get; set; } = "";
    public string MaKH { get; set; } = "";
    public string TenKhachHang { get; set; } = "";
    public string MaPhong { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public decimal DonGiaPhong { get; set; }
    public DateTime NgayNhan { get; set; }
    public DateTime NgayTra { get; set; }
    public int SoDem => Math.Max(1, (NgayTra.Date - NgayNhan.Date).Days);
    public decimal TienPhong => SoDem * DonGiaPhong;
    public List<ServiceLineViewModel> DichVu { get; set; } = [];
    public decimal TienDichVu => DichVu.Sum(x => x.ThanhTien);
    public decimal TongTien => TienPhong + TienDichVu;
}

public sealed class XmlCenterViewModel
{
    public string Entity { get; set; } = "KhachHang";
    public List<Dictionary<string, object?>> Preview { get; set; } = [];
    public string? Message { get; set; }
    public string? Error { get; set; }
}

public sealed class SearchResultViewModel
{
    public string Type { get; set; } = "";
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
}


public sealed class ServiceAggregateViewModel
{
    public string MaDV { get; set; } = "";
    public string TenDV { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal ThanhTien { get; set; }
}

public sealed class SyncResultViewModel
{
    public int Exported { get; set; }
    public int Inserted { get; set; }
    public int Updated { get; set; }
    public string XmlFile { get; set; } = "";
    public string? Error { get; set; }
}

public sealed class ReportResultViewModel
{
    public string XmlFile { get; set; } = "";
    public string HtmlFile { get; set; } = "";
    public int RoomCount { get; set; }
    public string? Error { get; set; }
}

public sealed class RoomRevenueRow
{
    public string MaPhong { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public string LoaiPhong { get; set; } = "";
    public string MaDatPhong { get; set; } = "";
    public string TenKhachHang { get; set; } = "";
    public DateTime NgayNhan { get; set; }
    public DateTime NgayTra { get; set; }
    public int SoDem { get; set; }
    public decimal TienPhong { get; set; }
    public decimal TienDichVu { get; set; }
    public decimal ThanhTien => TienPhong + TienDichVu;
}
