using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required, Display(Name = "Your full name")] public string FullName { get; set; } = "";
    [Required, Display(Name = "Company name")] public string CompanyName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, Compare(nameof(Password)), DataType(DataType.Password), Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = "";
}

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

public class ProjectFormViewModel
{
    public string? Id { get; set; }
    [Required, MinLength(2)] public string Name { get; set; } = "";
    [Required, MinLength(4)] public string Address { get; set; } = "";
    public string Contact { get; set; } = "";
}

public class ModelFormViewModel
{
    public string? Id { get; set; }
    [Required, MinLength(2)] public string Manufacturer { get; set; } = "";
    [Required, MinLength(2)] public string Model { get; set; } = "";
    [Required] public string EquipmentType { get; set; } = "Rooftop Unit";
    public string Capacity { get; set; } = "";
}

public class ProjectsPageViewModel
{
    public List<Project> Projects { get; set; } = [];
    public string Query { get; set; } = "";
    public string Status { get; set; } = "all";
}

public class ModelsPageViewModel
{
    public List<AcModel> Models { get; set; } = [];
}

public class TeamPageViewModel
{
    public List<TechnicianMember> Technicians { get; set; } = [];
}

public class TechnicianFormViewModel
{
    [Required, MinLength(2)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    [Required, MinLength(8)] public string TemporaryPassword { get; set; } = "Tech@12345";
    public string? EpaCertType { get; set; }
    public string? EpaCertNumber { get; set; }
    public string? EpaCertOrg { get; set; }
}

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

public class AttentionPageViewModel
{
    public List<AttentionCase> Cases { get; set; } = [];
    public string Filter { get; set; } = "open";
}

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

public class RecordsPageViewModel
{
    public List<ServiceRecord> Records { get; set; } = [];
    public string Query { get; set; } = "";
    public string Type { get; set; } = "all";
}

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

public class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password)] public string CurrentPassword { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)] public string NewPassword { get; set; } = "";
    [Required, Compare(nameof(NewPassword)), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = "";
}
