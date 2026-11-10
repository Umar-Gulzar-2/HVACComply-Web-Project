using System.ComponentModel.DataAnnotations;

namespace HVACComply.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";

    [Required]
    public string ClientName { get; set; } = "";

    public string Location { get; set; } = "";
}
