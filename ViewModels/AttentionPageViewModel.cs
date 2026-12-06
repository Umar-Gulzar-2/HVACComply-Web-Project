using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class AttentionPageViewModel
{
    public List<AttentionCase> Cases { get; set; } = [];
    public string Filter { get; set; } = "open";
}
