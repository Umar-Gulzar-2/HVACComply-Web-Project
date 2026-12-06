using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class ServiceFormViewModel
{
    [Required] public string ProjectId { get; set; } = "";
    [Required] public string UnitId { get; set; } = "";
    [Required] public string Type { get; set; } = "Maintenance";
    [Required] public DateTime ServiceDate { get; set; } = DateTime.Today;
    [Required, MinLength(5)] public string WorkPerformed { get; set; } = "";
    public decimal? RefrigerantQuantity { get; set; }
    public string RefrigerantType { get; set; } = "R-410A";
    public string Notes { get; set; } = "";
}
