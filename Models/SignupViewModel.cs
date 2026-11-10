using System.ComponentModel.DataAnnotations;

namespace HVACComply.Models;

public class SignupViewModel
{
    [Required]
    public string CompanyName { get; set; } = "";

    [Required]
    public string OwnerName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, MinLength(6), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, Compare("Password"), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
