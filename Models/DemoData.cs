namespace HVACComply.Models;

// sample records for this first MVC version
public static class DemoData
{
    public static List<Project> Projects { get; } = new()
    {
        new Project { Id = 1, Name = "City Mall HVAC", ClientName = "City Mall", Location = "Lahore" },
        new Project { Id = 2, Name = "Business Tower", ClientName = "ABC Properties", Location = "Lahore" }
    };

    public static List<AcModel> AcModels { get; } = new()
    {
        new AcModel { Id = 1, Manufacturer = "Carrier", ModelName = "30RB", EquipmentType = "Chiller" },
        new AcModel { Id = 2, Manufacturer = "Daikin", ModelName = "VRV", EquipmentType = "VRF" }
    };

    public static List<AcUnit> Units { get; } = new()
    {
        new AcUnit { Id = 1001, ProjectId = 1, AcModelId = 1, SerialNumber = "CR-10021", Refrigerant = "R-410A", FullCharge = 12.5m, InstallationDate = new DateTime(2025, 3, 12) },
        new AcUnit { Id = 1002, ProjectId = 1, AcModelId = 2, SerialNumber = "DK-20440", Refrigerant = "R-410A", FullCharge = 9.2m, InstallationDate = new DateTime(2025, 5, 8) }
    };

    public static List<ServiceRecord> Records { get; } = new()
    {
        new ServiceRecord { Id = 1, ProjectId = 1, UnitId = 1001, ServiceType = "Maintenance", WorkPerformed = "Checked filters and operating pressure.", TechnicianName = "Ali", ServiceDate = DateTime.Today.AddDays(-3) }
    };

    public static List<AttentionCase> AttentionCases { get; } = new()
    {
        new AttentionCase { Id = 1, UnitId = 1002, UnitName = "Daikin VRV (DK-20440)", Reason = "Service record needs admin review." }
    };
}
