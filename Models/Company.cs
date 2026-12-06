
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
