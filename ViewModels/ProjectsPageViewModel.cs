using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class ProjectsPageViewModel
{
    public List<Project> Projects { get; set; } = [];
    public string Query { get; set; } = "";
    public string Status { get; set; } = "all";
}
