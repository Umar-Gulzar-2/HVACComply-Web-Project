using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class TechnicianEditViewModel
{
    [Required] public string Id { get; set; } = "";
    [Required, MinLength(2)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string? EpaCertType { get; set; }
    public string? EpaCertNumber { get; set; }
    public string? EpaCertOrg { get; set; }
}
