namespace HVACComply.Models;

public class AttentionCase
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string UnitName { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Needs Admin Review";
    public string AdminDecision { get; set; } = "";
}
