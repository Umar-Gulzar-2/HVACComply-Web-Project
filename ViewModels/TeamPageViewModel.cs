using System.ComponentModel.DataAnnotations;
using HvacComply.Web.Models;

namespace HvacComply.Web.ViewModels;

public class TeamPageViewModel
{
    public List<TechnicianMember> Technicians { get; set; } = [];
}
