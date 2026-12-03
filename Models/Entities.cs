namespace HvacComply.Web.Models;

public class Company
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Ein { get; set; } = "";
    public string ContactName { get; set; } = "";
    public string Website { get; set; } = "";
    public int TechnicianCount { get; set; }
    public string EpaCertifications { get; set; } = "";
}

public class Project
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Status { get; set; } = "active";
    public string Contact { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public int UnitCount { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public int RecordCount { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public DateTime? LastService { get; set; }
}

public class AcModel
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Model { get; set; } = "";
    public string EquipmentType { get; set; } = "";
    public string Capacity { get; set; } = "";
    public string Status { get; set; } = "active";
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public int InstalledCount { get; set; }
}

public class AcUnit
{
    public string Id { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string ProjectId { get; set; } = "";
    public string ProjectName { get; set; } = "";
    public string ModelId { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string EquipmentType { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public DateTime InstallDate { get; set; }
    public string Refrigerant { get; set; } = "";
    public string FullCharge { get; set; } = "";
    public string Status { get; set; } = "active";
    public string? LastService { get; set; }
}

public class ServiceRecord
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string ProjectId { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string ProjectName { get; set; } = "";
    public string Type { get; set; } = "";
    public DateTime ServiceDate { get; set; }
    public string Technician { get; set; } = "";
    public string? TechnicianId { get; set; }
    public string WorkPerformed { get; set; } = "";
    public string RefrigerantAdded { get; set; } = "";
    public string Notes { get; set; } = "";
}

public class AttentionCase
{
    public string Id { get; set; } = "";
    public string CompanyId { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string ProjectName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "open";
    public string Priority { get; set; } = "medium";
    public DateTime Created { get; set; }
    public string Technician { get; set; } = "";
}

public class TechnicianMember
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Status { get; set; } = "active";
    public string? EpaCertType { get; set; }
    public string? EpaCertNumber { get; set; }
    public string? EpaCertOrg { get; set; }
    public int RecordsCount { get; set; }
}
