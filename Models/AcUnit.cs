
namespace HvacComply.Web.Models;

public class AcUnit
{
    public string Id { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string ProjectId { get; set; } = "";
    public string ProjectName { get; set; } = "";
    public string ModelId { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string EquipmentType { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public DateTime InstallDate { get; set; }
    public string Refrigerant { get; set; } = "";
    public string FullCharge { get; set; } = "";
    public string Status { get; set; } = "active";
    public string? LastService { get; set; }
}
