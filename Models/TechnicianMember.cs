
namespace HvacComply.Web.Models;

public class TechnicianMember
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Status { get; set; } = "active";
    public string? EpaCertType { get; set; }
    public string? EpaCertNumber { get; set; }
    public string? EpaCertOrg { get; set; }
    public int RecordsCount { get; set; }
}
