using System.ComponentModel.DataAnnotations;

namespace HVACComply.Models;

public class AcModel
{
    public int Id { get; set; }

    [Required]
    public string Manufacturer { get; set; } = "";

    [Required]
    public string ModelName { get; set; } = "";

    public string EquipmentType { get; set; } = "";
}
