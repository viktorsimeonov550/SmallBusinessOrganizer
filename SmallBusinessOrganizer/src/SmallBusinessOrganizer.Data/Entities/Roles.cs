namespace SmallBusinessOrganizer.Data.Entities;

/// <summary>Names of the application roles (stored in ASP.NET Core Identity).</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string WarehouseWorker = "WarehouseWorker";
    public const string Viewer = "Viewer";

    public static readonly string[] All = { Admin, Manager, WarehouseWorker, Viewer };

    public static string DisplayName(string role) => role switch
    {
        Admin => "Администратор",
        Manager => "Мениджър",
        WarehouseWorker => "Складов работник",
        Viewer => "Преглед",
        _ => role
    };
}
