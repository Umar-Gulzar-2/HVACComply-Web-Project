using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class ProfileViewModel
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string RoleName { get; set; } = "";
    public string? EpaCertType { get; set; }
    public string? EpaCertNumber { get; set; }
    public string? EpaCertOrg { get; set; }
    public Company Company { get; set; } = new();
}
