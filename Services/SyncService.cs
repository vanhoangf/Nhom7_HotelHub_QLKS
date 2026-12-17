using System.Globalization;
using System.Xml.Linq;
using HotelHub.Models;
using MySqlConnector;

namespace HotelHub.Services;

public sealed class SyncService
{
    private readonly string _mysql;
    private readonly string _dataDir;
    private readonly HotelRepository _repo;

    public SyncService(IConfiguration config, IWebHostEnvironment env, HotelRepository repo)
    {
        _mysql = config.GetConnectionString("MySql") ?? throw new InvalidOperationException("Thiếu ConnectionStrings:MySql");
        _dataDir = Path.Combine(env.ContentRootPath, "Data");
        _repo = repo;
    }

    public async Task<SyncResultViewModel> SyncServicesAsync()
    {
        var result = new SyncResultViewModel();
        var path = Path.Combine(_dataDir, "dichvu_sync.xml");
        try
        {
            var items = new List<XElement>();
            await using var con = new MySqlConnection(_mysql);
            await con.OpenAsync();
            const string sql = "SELECT MaDV,TenDV,DonGia,DonViTinh,TrangThai FROM DichVu ORDER BY MaDV";
            await using var cmd = new MySqlCommand(sql, con);
            await using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                items.Add(new XElement("DichVu",
                    new XAttribute("MaDV", rd.GetString(0)),
                    new XAttribute("TenDV", rd.GetString(1)),
                    new XAttribute("DonGia", rd.GetDecimal(2).ToString(CultureInfo.InvariantCulture)),
                    new XAttribute("DonViTinh", rd.GetString(3)),
                    new XAttribute("TrangThai", rd.GetString(4))));
            }
            new XDocument(new XElement("DichVuSync", items)).Save(path);
            result.Exported = items.Count;
            result.XmlFile = "dichvu_sync.xml";
            var (inserted, updated) = await _repo.UpsertServicesFromXmlAsync(path);
            result.Inserted = inserted;
            result.Updated = updated;
        }
        catch (Exception ex)
        {
            result.Error = ex.Message;
        }
        return result;
    }
}
