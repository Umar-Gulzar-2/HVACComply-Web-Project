using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class ProjectFormViewModel
{
    public string? Id { get; set; }
    [Required, MinLength(2)] public string Name { get; set; } = "";
    [Required, MinLength(4)] public string Address { get; set; } = "";
    public string Contact { get; set; } = "";
}
