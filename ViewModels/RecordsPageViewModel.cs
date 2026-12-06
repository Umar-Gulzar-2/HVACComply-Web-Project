using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class RecordsPageViewModel
{
    public List<ServiceRecord> Records { get; set; } = [];
    public string Query { get; set; } = "";
    public string Type { get; set; } = "all";
}
