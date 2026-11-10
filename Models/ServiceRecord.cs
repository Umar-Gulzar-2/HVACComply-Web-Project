using System.ComponentModel.DataAnnotations;

namespace HVACComply.Models;

public class ServiceRecord
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int UnitId { get; set; }

    [Required]
    public string ServiceType { get; set; } = "";

    [Required]
    public string WorkPerformed { get; set; } = "";

    public decimal RefrigerantAdded { get; set; }
    public string TestNotes { get; set; } = "";
    public string TechnicianName { get; set; } = "Demo Technician";
    public DateTime ServiceDate { get; set; } = DateTime.Today;
}
