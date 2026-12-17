namespace HotelHub.Infrastructure;

public static class AppRoles
{
    public const string Admin = "ADMIN";
    public const string Receptionist = "LE_TAN";

    public static string DisplayName(string? role) => role?.ToUpperInvariant() switch
    {
        Admin => "Quản trị viên",
        Receptionist => "Lễ tân",
        _ => role ?? "Không xác định"
    };
}
