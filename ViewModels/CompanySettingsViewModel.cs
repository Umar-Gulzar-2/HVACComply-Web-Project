using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class CompanySettingsViewModel
{
    public string Id { get; set; } = "";
    [Required] public string Name { get; set; } = "";
    public string Ein { get; set; } = "";
    public string ContactName { get; set; } = "";
    [EmailAddress] public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Website { get; set; } = "";
    public string Address { get; set; } = "";
    public int TechnicianCount { get; set; }
    public string EpaCertifications { get; set; } = "";
}
