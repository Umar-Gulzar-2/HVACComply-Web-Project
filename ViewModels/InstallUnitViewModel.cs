using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class InstallUnitViewModel
{
    [Required] public string ProjectId { get; set; } = "";
    [Required] public string ModelId { get; set; } = "";
    [Required, MinLength(3)] public string SerialNumber { get; set; } = "";
    [Required] public DateTime InstallDate { get; set; } = DateTime.Today;
    [Required] public string Refrigerant { get; set; } = "R-410A";
    [Required] public string FullCharge { get; set; } = "";
    public List<Project> Projects { get; set; } = [];
    public List<AcModel> Models { get; set; } = [];
}
