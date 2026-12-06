using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class RegisterViewModel
{
    [Required, Display(Name = "Your full name")] public string FullName { get; set; } = "";
    [Required, Display(Name = "Company name")] public string CompanyName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, Compare(nameof(Password)), DataType(DataType.Password), Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = "";
}
