using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class DashboardViewModel
{
    public Company Company { get; set; } = new();
    public int ActiveProjects { get; set; }
    public int ActiveTechnicians { get; set; }
    public int Units { get; set; }
    public int Records { get; set; }
    public int OpenCases { get; set; }
    public List<ServiceRecord> RecentRecords { get; set; } = [];
}
