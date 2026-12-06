
namespace HvacComply.Web.Models;

public class ServiceRecord
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string ProjectId { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string ProjectName { get; set; } = "";
    public string Type { get; set; } = "";
    public DateTime ServiceDate { get; set; }
    public string Technician { get; set; } = "";
    public string? TechnicianId { get; set; }
    public string WorkPerformed { get; set; } = "";
    public string RefrigerantAdded { get; set; } = "";
    public string Notes { get; set; } = "";
}
