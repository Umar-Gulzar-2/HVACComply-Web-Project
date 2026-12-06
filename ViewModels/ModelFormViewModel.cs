using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class ModelFormViewModel
{
    public string? Id { get; set; }
    [Required, MinLength(2)] public string Manufacturer { get; set; } = "";
    [Required, MinLength(2)] public string Model { get; set; } = "";
    [Required] public string EquipmentType { get; set; } = "Rooftop Unit";
    public string Capacity { get; set; } = "";
}
