using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize]
public class DashboardController(
    UserManager<ApplicationUser> userManager,
    ICompanyRepository companyRepository,
    IProjectRepository projectRepository,
    IEquipmentRepository equipmentRepository,
    IServiceRecordRepository recordRepository,
    IAttentionRepository attentionRepository) : BaseController(userManager)
{
    public async Task<IActionResult> Index()
    {
        var company = await companyRepository.GetAsync(CompanyId) ?? new Company { Name = "Your company" };
        var projects = await projectRepository.GetAllAsync(CompanyId);
        var units = await equipmentRepository.GetUnitsAsync(CompanyId);
        var records = await recordRepository.GetAllAsync(CompanyId);
        var openCases = await attentionRepository.CountOpenAsync(CompanyId);
        var technicians = await userManager.GetUsersInRoleAsync(AppRoles.Technician);
        var activeTechnicians = technicians.Count(x => x.CompanyId == CompanyId && x.IsActive);

        return View(new DashboardViewModel
        {
            Company = company,
            ActiveProjects = projects.Count(x => x.Status == "active"),
            ActiveTechnicians = activeTechnicians,
            Units = units.Count,
            Records = records.Count,
            OpenCases = openCases,
            RecentRecords = records.OrderByDescending(x => x.ServiceDate).Take(3).ToList()
        });
    }
}
