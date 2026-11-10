using System.ComponentModel.DataAnnotations;

namespace HVACComply.Models;

public class AcUnit
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int AcModelId { get; set; }

    [Required]
    public string SerialNumber { get; set; } = "";

    public string Refrigerant { get; set; } = "";
    public decimal FullCharge { get; set; }
    public DateTime InstallationDate { get; set; } = DateTime.Today;
}
