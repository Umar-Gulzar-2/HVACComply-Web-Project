using Microsoft.AspNetCore.Identity;

namespace HvacComply.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? EpaCertType { get; set; }
    public string? EpaCertNumber { get; set; }
    public string? EpaCertOrg { get; set; }
}

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Technician = "Technician";
}
