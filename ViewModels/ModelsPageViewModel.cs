using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class ModelsPageViewModel
{
    public List<AcModel> Models { get; set; } = [];
}
