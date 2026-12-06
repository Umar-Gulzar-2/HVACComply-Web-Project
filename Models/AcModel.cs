
namespace HvacComply.Web.Models;

public class AcModel
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Model { get; set; } = "";
    public string EquipmentType { get; set; } = "";
    public string Capacity { get; set; } = "";
    public string Status { get; set; } = "active";
    public int InstalledCount { get; set; }
}
