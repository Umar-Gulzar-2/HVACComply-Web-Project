
namespace HvacComply.Web.Models;

public class Project
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Status { get; set; } = "active";
    public string Contact { get; set; } = "";
    public int UnitCount { get; set; }
    public int RecordCount { get; set; }
    public DateTime? LastService { get; set; }
}
