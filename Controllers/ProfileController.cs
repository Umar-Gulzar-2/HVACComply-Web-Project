using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize]
public class ProfileController : BaseController
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly ICompanyRepository companies;

    public ProfileController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ICompanyRepository companies)
        : base(userManager)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.companies = companies;
    }
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Challenge();
        var company = await companies.GetAsync(CompanyId) ?? new Company();
        var roles = await userManager.GetRolesAsync(user);
        return View(new ProfileViewModel
        {
            FullName = user.FullName, Email = user.Email ?? "", PhoneNumber = user.PhoneNumber ?? "",
            RoleName = roles.FirstOrDefault() ?? "User", EpaCertType = user.EpaCertType,
            EpaCertNumber = user.EpaCertNumber, EpaCertOrg = user.EpaCertOrg, Company = company
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(ProfileViewModel model)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Challenge();
        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber.Trim();
        user.EpaCertType = string.IsNullOrWhiteSpace(model.EpaCertType) ? null : model.EpaCertType;
        user.EpaCertNumber = string.IsNullOrWhiteSpace(model.EpaCertNumber) ? null : model.EpaCertNumber;
        user.EpaCertOrg = string.IsNullOrWhiteSpace(model.EpaCertOrg) ? null : model.EpaCertOrg;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            var company = await companies.GetAsync(CompanyId) ?? new Company();
            model.Company = company;
            return View("Index", model);
        }
        await signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Check the password fields and try again.";
            return RedirectToAction(nameof(Index));
        }
        var user = await GetCurrentUserAsync();
        if (user is null) return Challenge();
        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(x => x.Description));
            return RedirectToAction(nameof(Index));
        }
        await signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Password changed successfully.";
        return RedirectToAction(nameof(Index));
    }
}
