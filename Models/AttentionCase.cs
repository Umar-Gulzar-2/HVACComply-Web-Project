
namespace HvacComply.Web.Models;

public class AttentionCase
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string ProjectName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "open";
    public string Priority { get; set; } = "medium";
    public DateTime Created { get; set; }
    public string Technician { get; set; } = "";
}
