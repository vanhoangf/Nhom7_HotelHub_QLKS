using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using HotelHub.Models;
using Microsoft.Data.SqlClient;

namespace HotelHub.Services;

public sealed class HotelRepository
{
    private readonly string _connectionString;
    private readonly string _dataDir;

    public HotelRepository(IConfiguration config, IWebHostEnvironment env)
    {
        _connectionString = config.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:SqlServer");
        _dataDir = Path.Combine(env.ContentRootPath, "Data");
    }

    private SqlConnection CreateConnection() => new(_connectionString);

    public async Task<(bool Ok, string FullName, string Role)> ValidateLoginAsync(string username, string password)
    {
        await using var con = CreateConnection();
        await con.OpenAsync();
        const string sql = "SELECT HoTen,VaiTro,MatKhauHash,TrangThai FROM TaiKhoan WHERE TenDangNhap=@u";
        await using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@u", username);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return (false, "", "");
        if (!reader.GetBoolean(3)) return (false, "", "");
        var expected = reader.GetString(2);
        var actual = Sha256(password);
        return string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase)
            ? (true, reader.GetString(0), reader.GetString(1))
            : (false, "", "");
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var vm = new DashboardViewModel();
        await using var con = CreateConnection();
        try
        {
            await con.OpenAsync();
            vm.Customers = await ScalarIntAsync(con, "SELECT COUNT(*) FROM KhachHang");
            vm.Rooms = await ScalarIntAsync(con, "SELECT COUNT(*) FROM Phong");
            vm.Services = await ScalarIntAsync(con, "SELECT COUNT(*) FROM DichVu");
            vm.Bookings = await ScalarIntAsync(con, "SELECT COUNT(*) FROM DatPhong");
        }
        catch (Exception ex)
        {
            vm.DatabaseError = ex.Message;
        }
        return vm;
    }

    public async Task<List<Dictionary<string, object?>>> PreviewAsync(string entity)
    {
        var sql = entity switch
        {
            "KhachHang" => "SELECT TOP 20 MaKH,HoTen,SDT,Email,CCCD,DiaChi FROM KhachHang ORDER BY MaKH",
            "Phong" => "SELECT TOP 20 p.MaPhong,p.TenPhong,lp.TenLoai AS LoaiPhong,lp.DonGia AS GiaPhong,p.TrangThai FROM Phong p JOIN LoaiPhong lp ON p.MaLoai=lp.MaLoai ORDER BY p.MaPhong",
            "DichVu" => "SELECT TOP 20 MaDV,TenDV,DonGia,DonViTinh,TrangThai FROM DichVu ORDER BY MaDV",
            "DatPhong" => "SELECT TOP 20 MaDatPhong,MaKH,MaPhong,NgayNhan,NgayTra,SoNguoi,TrangThai FROM DatPhong ORDER BY MaDatPhong",
            _ => throw new ArgumentException("Loại dữ liệu không hợp lệ.")
        };

        var list = new List<Dictionary<string, object?>>();
        await using var con = CreateConnection();
        await con.OpenAsync();
        await using var cmd = new SqlCommand(sql, con);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (var i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            list.Add(row);
        }
        return list;
    }

    public async Task<string> ExportEntityToXmlAsync(string entity)
    {
        var fileName = entity switch
        {
            "KhachHang" => "khachhang.xml",
            "Phong" => "phong.xml",
            "DichVu" => "dichvu.xml",
            "DatPhong" => "datphong.xml",
            _ => throw new ArgumentException("Loại dữ liệu không hợp lệ.")
        };

        var rows = await PreviewAllAsync(entity);
        XDocument doc = entity switch
        {
            "KhachHang" => new XDocument(new XElement("KhachHang", rows.Select(r =>
                new XElement("Khach",
                    Attr("MaKH", r), Attr("HoTen", r), Attr("SDT", r), Attr("Email", r), Attr("CCCD", r), Attr("DiaChi", r))))),
            "Phong" => new XDocument(new XElement("PhongList", rows.Select(r =>
                new XElement("Room",
                    Attr("MaPhong", r), Attr("TenPhong", r), Attr("LoaiPhong", r), Attr("GiaPhong", r), Attr("TrangThai", r))))),
            "DichVu" => new XDocument(new XElement("DichVuList", rows.Select(r =>
                new XElement("DichVu",
                    Attr("MaDV", r), Attr("TenDV", r), Attr("DonGia", r), Attr("DonViTinh", r), Attr("TrangThai", r))))),
            "DatPhong" => new XDocument(new XElement("DatPhongList", rows.Select(r =>
                new XElement("DatPhong",
                    Attr("MaDatPhong", r), Attr("MaKH", r), Attr("MaPhong", r), Attr("NgayNhan", r), Attr("NgayTra", r), Attr("SoNguoi", r), Attr("TrangThai", r))))),
            _ => throw new InvalidOperationException()
        };
        var path = Path.Combine(_dataDir, fileName);
        doc.Save(path);
        return fileName;
    }

    public async Task<List<string>> ExportAllAsync()
    {
        var files = new List<string>();
        foreach (var entity in new[] { "KhachHang", "Phong", "DichVu", "DatPhong" })
            files.Add(await ExportEntityToXmlAsync(entity));
        await ExportServiceDetailsAsync();
        files.Add("chitietdichvu.xml");
        return files;
    }

    public async Task<int> ImportEntityFromXmlAsync(string entity)
    {
        var file = entity switch
        {
            "KhachHang" => "khachhang.xml",
            "Phong" => "phong.xml",
            "DichVu" => "dichvu.xml",
            "DatPhong" => "datphong.xml",
            _ => throw new ArgumentException("Loại dữ liệu không hợp lệ.")
        };
        var path = Path.Combine(_dataDir, file);
        if (!File.Exists(path)) throw new FileNotFoundException("Không tìm thấy XML.", path);
        var doc = XDocument.Load(path);
        var count = 0;
        await using var con = CreateConnection();
        await con.OpenAsync();
        await using var tx = (SqlTransaction)await con.BeginTransactionAsync();
        try
        {
            if (entity == "KhachHang")
            {
                foreach (var x in doc.Descendants("Khach"))
                {
                    const string sql = """
                    MERGE KhachHang AS T
                    USING (SELECT @MaKH MaKH) AS S ON T.MaKH=S.MaKH
                    WHEN MATCHED THEN UPDATE SET HoTen=@HoTen,SDT=@SDT,Email=@Email,CCCD=@CCCD,DiaChi=@DiaChi
                    WHEN NOT MATCHED THEN INSERT(MaKH,HoTen,SDT,Email,CCCD,DiaChi) VALUES(@MaKH,@HoTen,@SDT,@Email,@CCCD,@DiaChi);
                    """;
                    await using var cmd = new SqlCommand(sql, con, tx);
                    Add(cmd, "@MaKH", A(x, "MaKH")); Add(cmd, "@HoTen", A(x, "HoTen")); Add(cmd, "@SDT", A(x, "SDT"));
                    Add(cmd, "@Email", A(x, "Email")); Add(cmd, "@CCCD", A(x, "CCCD")); Add(cmd, "@DiaChi", A(x, "DiaChi"));
                    await cmd.ExecuteNonQueryAsync(); count++;
                }
            }
            else if (entity == "DichVu")
            {
                foreach (var x in doc.Descendants("DichVu"))
                {
                    const string sql = """
                    MERGE DichVu AS T
                    USING (SELECT @MaDV MaDV) AS S ON T.MaDV=S.MaDV
                    WHEN MATCHED THEN UPDATE SET TenDV=@TenDV,DonGia=@DonGia,DonViTinh=@DonViTinh,TrangThai=@TrangThai
                    WHEN NOT MATCHED THEN INSERT(MaDV,TenDV,DonGia,DonViTinh,TrangThai) VALUES(@MaDV,@TenDV,@DonGia,@DonViTinh,@TrangThai);
                    """;
                    await using var cmd = new SqlCommand(sql, con, tx);
                    Add(cmd, "@MaDV", A(x, "MaDV")); Add(cmd, "@TenDV", A(x, "TenDV"));
                    cmd.Parameters.AddWithValue("@DonGia", Decimal(A(x, "DonGia")));
                    Add(cmd, "@DonViTinh", A(x, "DonViTinh")); Add(cmd, "@TrangThai", A(x, "TrangThai"));
                    await cmd.ExecuteNonQueryAsync(); count++;
                }
            }
            else if (entity == "Phong")
            {
                foreach (var x in doc.Descendants("Room"))
                {
                    const string sql = """
                    DECLARE @MaLoai VARCHAR(10)=(SELECT TOP 1 MaLoai FROM LoaiPhong WHERE TenLoai=@LoaiPhong);
                    IF @MaLoai IS NULL THROW 50001, N'Không tìm thấy loại phòng tương ứng', 1;
                    UPDATE LoaiPhong SET DonGia=@GiaPhong WHERE MaLoai=@MaLoai;
                    MERGE Phong AS T USING (SELECT @MaPhong MaPhong) AS S ON T.MaPhong=S.MaPhong
                    WHEN MATCHED THEN UPDATE SET TenPhong=@TenPhong,MaLoai=@MaLoai,TrangThai=@TrangThai
                    WHEN NOT MATCHED THEN INSERT(MaPhong,TenPhong,MaLoai,TrangThai) VALUES(@MaPhong,@TenPhong,@MaLoai,@TrangThai);
                    """;
                    await using var cmd = new SqlCommand(sql, con, tx);
                    Add(cmd, "@MaPhong", A(x, "MaPhong")); Add(cmd, "@TenPhong", A(x, "TenPhong"));
                    Add(cmd, "@LoaiPhong", A(x, "LoaiPhong")); cmd.Parameters.AddWithValue("@GiaPhong", Decimal(A(x, "GiaPhong"))); Add(cmd, "@TrangThai", A(x, "TrangThai"));
                    await cmd.ExecuteNonQueryAsync(); count++;
                }
            }
            else if (entity == "DatPhong")
            {
                foreach (var x in doc.Descendants("DatPhong"))
                {
                    const string sql = """
                    MERGE DatPhong AS T USING (SELECT @MaDatPhong MaDatPhong) AS S ON T.MaDatPhong=S.MaDatPhong
                    WHEN MATCHED THEN UPDATE SET MaKH=@MaKH,MaPhong=@MaPhong,NgayNhan=@NgayNhan,NgayTra=@NgayTra,SoNguoi=@SoNguoi,TrangThai=@TrangThai
                    WHEN NOT MATCHED THEN INSERT(MaDatPhong,MaKH,MaPhong,NgayNhan,NgayTra,SoNguoi,TrangThai)
                    VALUES(@MaDatPhong,@MaKH,@MaPhong,@NgayNhan,@NgayTra,@SoNguoi,@TrangThai);
                    """;
                    await using var cmd = new SqlCommand(sql, con, tx);
                    Add(cmd, "@MaDatPhong", A(x, "MaDatPhong")); Add(cmd, "@MaKH", A(x, "MaKH")); Add(cmd, "@MaPhong", A(x, "MaPhong"));
                    cmd.Parameters.AddWithValue("@NgayNhan", DateTime.Parse(A(x, "NgayNhan"), CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@NgayTra", DateTime.Parse(A(x, "NgayTra"), CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@SoNguoi", int.Parse(A(x, "SoNguoi")));
                    Add(cmd, "@TrangThai", A(x, "TrangThai"));
                    await cmd.ExecuteNonQueryAsync(); count++;
                }
            }
            await tx.CommitAsync();
            return count;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<List<RoomRevenueRow>> GetRoomRevenueAsync()
    {
        const string sql = """
        SELECT p.MaPhong,p.TenPhong,lp.TenLoai,dp.MaDatPhong,kh.HoTen,dp.NgayNhan,dp.NgayTra,
               DATEDIFF(DAY,dp.NgayNhan,dp.NgayTra) SoDem,
               CAST(DATEDIFF(DAY,dp.NgayNhan,dp.NgayTra)*lp.DonGia AS DECIMAL(18,2)) TienPhong,
               CAST(ISNULL(SUM(ct.SoLuong*ct.DonGia),0) AS DECIMAL(18,2)) TienDichVu
        FROM DatPhong dp
        JOIN KhachHang kh ON dp.MaKH=kh.MaKH
        JOIN Phong p ON dp.MaPhong=p.MaPhong
        JOIN LoaiPhong lp ON p.MaLoai=lp.MaLoai
        LEFT JOIN ChiTietDichVu ct ON dp.MaDatPhong=ct.MaDatPhong
        WHERE dp.TrangThai<>N'Đã hủy'
        GROUP BY p.MaPhong,p.TenPhong,lp.TenLoai,lp.DonGia,dp.MaDatPhong,kh.HoTen,dp.NgayNhan,dp.NgayTra
        ORDER BY p.MaPhong,dp.MaDatPhong;
        """;
        var list = new List<RoomRevenueRow>();
        await using var con = CreateConnection();
        await con.OpenAsync();
        await using var cmd = new SqlCommand(sql, con);
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new RoomRevenueRow
            {
                MaPhong = rd.GetString(0), TenPhong = rd.GetString(1), LoaiPhong = rd.GetString(2), MaDatPhong = rd.GetString(3),
                TenKhachHang = rd.GetString(4), NgayNhan = rd.GetDateTime(5), NgayTra = rd.GetDateTime(6), SoDem = rd.GetInt32(7),
                TienPhong = rd.GetDecimal(8), TienDichVu = rd.GetDecimal(9)
            });
        }
        return list;
    }

    public async Task<(int inserted, int updated)> UpsertServicesFromXmlAsync(string xmlPath)
    {
        var doc = XDocument.Load(xmlPath);
        var inserted = 0; var updated = 0;
        await using var con = CreateConnection();
        await con.OpenAsync();
        foreach (var x in doc.Descendants("DichVu"))
        {
            const string existsSql = "SELECT COUNT(*) FROM DichVu WHERE MaDV=@MaDV";
            await using var check = new SqlCommand(existsSql, con);
            Add(check, "@MaDV", A(x, "MaDV"));
            var exists = Convert.ToInt32(await check.ExecuteScalarAsync()) > 0;
            const string sql = """
            MERGE DichVu AS T USING(SELECT @MaDV MaDV) S ON T.MaDV=S.MaDV
            WHEN MATCHED THEN UPDATE SET TenDV=@TenDV,DonGia=@DonGia,DonViTinh=@DonViTinh,TrangThai=@TrangThai
            WHEN NOT MATCHED THEN INSERT(MaDV,TenDV,DonGia,DonViTinh,TrangThai) VALUES(@MaDV,@TenDV,@DonGia,@DonViTinh,@TrangThai);
            """;
            await using var cmd = new SqlCommand(sql, con);
            Add(cmd, "@MaDV", A(x, "MaDV")); Add(cmd, "@TenDV", A(x, "TenDV"));
            cmd.Parameters.AddWithValue("@DonGia", Decimal(A(x, "DonGia")));
            Add(cmd, "@DonViTinh", A(x, "DonViTinh")); Add(cmd, "@TrangThai", A(x, "TrangThai"));
            await cmd.ExecuteNonQueryAsync();
            if (exists) updated++; else inserted++;
        }
        return (inserted, updated);
    }

    private async Task<List<Dictionary<string, object?>>> PreviewAllAsync(string entity)
    {
        var sql = entity switch
        {
            "KhachHang" => "SELECT MaKH,HoTen,SDT,Email,CCCD,DiaChi FROM KhachHang ORDER BY MaKH",
            "Phong" => "SELECT p.MaPhong,p.TenPhong,lp.TenLoai AS LoaiPhong,lp.DonGia AS GiaPhong,p.TrangThai FROM Phong p JOIN LoaiPhong lp ON p.MaLoai=lp.MaLoai ORDER BY p.MaPhong",
            "DichVu" => "SELECT MaDV,TenDV,DonGia,DonViTinh,TrangThai FROM DichVu ORDER BY MaDV",
            "DatPhong" => "SELECT MaDatPhong,MaKH,MaPhong,NgayNhan,NgayTra,SoNguoi,TrangThai FROM DatPhong ORDER BY MaDatPhong",
            _ => throw new ArgumentException("Loại dữ liệu không hợp lệ.")
        };
        var list = new List<Dictionary<string, object?>>();
        await using var con = CreateConnection(); await con.OpenAsync();
        await using var cmd = new SqlCommand(sql, con); await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (var i = 0; i < rd.FieldCount; i++) row[rd.GetName(i)] = rd.IsDBNull(i) ? null : rd.GetValue(i);
            list.Add(row);
        }
        return list;
    }

    private async Task ExportServiceDetailsAsync()
    {
        const string sql = "SELECT MaDatPhong,MaDV,SoLuong,DonGia,NgaySuDung FROM ChiTietDichVu ORDER BY MaDatPhong,MaCTDV";
        var items = new List<XElement>();
        await using var con = CreateConnection(); await con.OpenAsync();
        await using var cmd = new SqlCommand(sql, con); await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            items.Add(new XElement("ChiTiet",
                new XAttribute("MaDatPhong", rd.GetString(0)),
                new XAttribute("MaDV", rd.GetString(1)),
                new XAttribute("SoLuong", rd.GetInt32(2)),
                new XAttribute("DonGia", rd.GetDecimal(3).ToString(CultureInfo.InvariantCulture)),
                new XAttribute("NgaySuDung", rd.GetDateTime(4).ToString("s"))));
        }
        new XDocument(new XElement("ChiTietDichVuList", items)).Save(Path.Combine(_dataDir, "chitietdichvu.xml"));
    }

    private static async Task<int> ScalarIntAsync(SqlConnection con, string sql)
    {
        await using var cmd = new SqlCommand(sql, con);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private static XAttribute Attr(string name, Dictionary<string, object?> row)
    {
        var value = row.TryGetValue(name, out var v) && v is not null
            ? v is DateTime dt ? dt.ToString("s") : Convert.ToString(v, CultureInfo.InvariantCulture) ?? ""
            : "";
        return new XAttribute(name, value);
    }

    private static void Add(SqlCommand cmd, string name, string value) => cmd.Parameters.AddWithValue(name, value ?? "");
    private static string A(XElement e, string name) => (string?)e.Attribute(name) ?? "";
    private static decimal Decimal(string s) => decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0;
    private static string Sha256(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
}
