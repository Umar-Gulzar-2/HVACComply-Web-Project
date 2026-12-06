using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace HvacComply.Web.Controllers;

[Authorize]
public class DashboardController : BaseController
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly ICompanyRepository companyRepository;
    private readonly IProjectRepository projectRepository;
    private readonly IEquipmentRepository equipmentRepository;
    private readonly IServiceRecordRepository recordRepository;
    private readonly IAttentionRepository attentionRepository;
    private readonly IMemoryCache cache;

    public DashboardController(UserManager<ApplicationUser> userManager, ICompanyRepository companyRepository,
        IProjectRepository projectRepository, IEquipmentRepository equipmentRepository,
        IServiceRecordRepository recordRepository, IAttentionRepository attentionRepository, IMemoryCache cache)
        : base(userManager)
    {
        this.userManager = userManager;
        this.companyRepository = companyRepository;
        this.projectRepository = projectRepository;
        this.equipmentRepository = equipmentRepository;
        this.recordRepository = recordRepository;
        this.attentionRepository = attentionRepository;
        this.cache = cache;
    }
    public async Task<IActionResult> Index()
    {
        var cacheKey = $"dashboard:{CompanyId}";
        var model = await cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
            var company = await companyRepository.GetAsync(CompanyId) ?? new Company { Name = "Your company" };
            var projects = await projectRepository.GetAllAsync(CompanyId);
            var units = await equipmentRepository.GetUnitsAsync(CompanyId);
            var records = await recordRepository.GetAllAsync(CompanyId);
            var openCases = await attentionRepository.CountOpenAsync(CompanyId);
            var technicians = await userManager.GetUsersInRoleAsync(AppRoles.Technician);
            var activeTechnicians = technicians.Count(x => x.CompanyId == CompanyId && x.IsActive);
            return new DashboardViewModel
            {
                Company = company,
                ActiveProjects = projects.Count(x => x.Status == "active"),
                ActiveTechnicians = activeTechnicians,
                Units = units.Count,
                Records = records.Count,
                OpenCases = openCases,
                RecentRecords = records.OrderByDescending(x => x.ServiceDate).Take(5).ToList()
            };
        });
        return View(model);
    }
}
