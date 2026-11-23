using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class CompanyController(UserManager<ApplicationUser> userManager, ICompanyRepository companies)
    : BaseController(userManager)
{
    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        var company = await companies.GetAsync(CompanyId);
        if (company is null) return NotFound();
        return View(new CompanySettingsViewModel
        {
            Id = company.Id, Name = company.Name, Ein = company.Ein, ContactName = company.ContactName,
            Email = company.Email, Phone = company.Phone, Website = company.Website, Address = company.Address,
            TechnicianCount = company.TechnicianCount, EpaCertifications = company.EpaCertifications
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(CompanySettingsViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var company = await companies.GetAsync(CompanyId);
        if (company is null) return NotFound();
        company.Name = model.Name.Trim(); company.Ein = model.Ein.Trim(); company.ContactName = model.ContactName.Trim();
        company.Email = model.Email.Trim(); company.Phone = model.Phone.Trim(); company.Website = model.Website.Trim();
        company.Address = model.Address.Trim(); company.TechnicianCount = model.TechnicianCount;
        company.EpaCertifications = model.EpaCertifications.Trim();
        await companies.UpdateAsync(company);
        TempData["Success"] = "Company settings saved.";
        return RedirectToAction(nameof(Settings));
    }
}
