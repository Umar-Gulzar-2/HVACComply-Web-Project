using System.Text;
using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.Services;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize]
public class RecordsController(
    UserManager<ApplicationUser> userManager,
    IServiceRecordRepository records,
    ICompanyRepository companies,
    IReportService reportService) : BaseController(userManager)
{
    public async Task<IActionResult> Index(string? q, string type = "all")
    {
        var all = await records.GetAllAsync(CompanyId, q, type);
        return View(new RecordsPageViewModel { Records = all.ToList(), Query = q ?? "", Type = type });
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Export()
    {
        var company = await companies.GetAsync(CompanyId) ?? new Company { Name = "HVAC Comply" };
        var all = await records.GetAllAsync(CompanyId);
        var report = reportService.BuildCompanyReport(company, all, DisplayName);
        var fileName = $"{company.Name.Replace(' ', '-')}-service-history-{DateTime.Today:yyyyMMdd}.txt";
        return File(Encoding.UTF8.GetBytes(report), "text/plain; charset=utf-8", fileName);
    }
}
