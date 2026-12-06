using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class TeamController : BaseController
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IServiceRecordRepository records;

    public TeamController(UserManager<ApplicationUser> userManager, IServiceRecordRepository records)
        : base(userManager)
    {
        this.userManager = userManager;
        this.records = records;
    }
    public async Task<IActionResult> Index()
    {
        var users = await userManager.GetUsersInRoleAsync(AppRoles.Technician);
        var filtered = users.Where(x => x.CompanyId == CompanyId).OrderBy(x => x.FullName).ToList();
        var vm = filtered.Select(x => new TechnicianMember
        {
            Id = x.Id, FullName = x.FullName, Email = x.Email ?? "", PhoneNumber = x.PhoneNumber ?? "",
            Status = x.IsActive ? "active" : "inactive", EpaCertType = x.EpaCertType,
            EpaCertNumber = x.EpaCertNumber, EpaCertOrg = x.EpaCertOrg
        }).ToList();
        return View(new TeamPageViewModel { Technicians = vm });
    }

    [HttpGet]
    public IActionResult Create() => View(new TechnicianFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TechnicianFormViewModel model)
    {
        if (!ModelState.IsValid) return Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest"
            ? Json(new { success = false, message = "Please check the technician details." })
            : View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(), Email = model.Email.Trim(), FullName = model.FullName.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(), CompanyId = CompanyId, EmailConfirmed = true, IsActive = true,
            EpaCertType = NullIfEmpty(model.EpaCertType), EpaCertNumber = NullIfEmpty(model.EpaCertNumber),
            EpaCertOrg = NullIfEmpty(model.EpaCertOrg)
        };
        var created = await userManager.CreateAsync(user, model.TemporaryPassword);
        if (!created.Succeeded)
        {
            var error = string.Join(" ", created.Errors.Select(x => x.Description));
            if (Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest") return Json(new { success = false, message = error });
            foreach (var item in created.Errors) ModelState.AddModelError(string.Empty, item.Description);
            return View(model);
        }

        var roleResult = await userManager.AddToRoleAsync(user, AppRoles.Technician);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            var error = string.Join(" ", roleResult.Errors.Select(x => x.Description));
            if (Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest") return Json(new { success = false, message = error });
            ModelState.AddModelError(string.Empty, error);
            return View(model);
        }

        if (Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest") return Json(new { success = true, message = "Technician account created.", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await FindTechnicianAsync(id);
        if (user is null) return NotFound();
        return View(new TechnicianEditViewModel
        {
            Id = user.Id, FullName = user.FullName, Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber ?? "", EpaCertType = user.EpaCertType,
            EpaCertNumber = user.EpaCertNumber, EpaCertOrg = user.EpaCertOrg
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TechnicianEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            if (IsAjax()) return BadRequest(new { success = false, message = "Please check the technician details." });
            return View(model);
        }

        var user = await FindTechnicianAsync(model.Id);
        if (user is null) return NotFound();

        var normalizedEmail = model.Email.Trim();
        var sameEmailUser = await userManager.FindByEmailAsync(normalizedEmail);
        if (sameEmailUser is not null && sameEmailUser.Id != user.Id)
        {
            ModelState.AddModelError(nameof(model.Email), "That email address is already used by another account.");
            if (IsAjax()) return BadRequest(new { success = false, message = "That email address is already used by another account." });
            return View(model);
        }

        user.FullName = model.FullName.Trim();
        user.Email = normalizedEmail;
        user.UserName = normalizedEmail;
        user.PhoneNumber = model.PhoneNumber.Trim();
        user.EpaCertType = NullIfEmpty(model.EpaCertType);
        user.EpaCertNumber = NullIfEmpty(model.EpaCertNumber);
        user.EpaCertOrg = NullIfEmpty(model.EpaCertOrg);

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var error = string.Join(" ", result.Errors.Select(x => x.Description));
            if (IsAjax()) return BadRequest(new { success = false, message = error });
            foreach (var item in result.Errors) ModelState.AddModelError(string.Empty, item.Description);
            return View(model);
        }

        await userManager.UpdateSecurityStampAsync(user);
        if (IsAjax()) return Json(new { success = true, message = "Technician details updated.", redirectUrl = Url.Action(nameof(Index)) });
        TempData["Success"] = "Technician details updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        var user = await FindTechnicianAsync(id);
        if (user is null) return NotFound();
        user.IsActive = !user.IsActive;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded) return BadRequest(new { success = false, message = string.Join(" ", result.Errors.Select(x => x.Description)) });
        if (!user.IsActive) await userManager.UpdateSecurityStampAsync(user);
        return Json(new { success = true, status = user.IsActive ? "active" : "inactive", message = user.IsActive ? "Technician reactivated." : "Technician deactivated." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await FindTechnicianAsync(id);
        if (user is null) return NotFound();
        if (user.Id == CurrentUserId) return BadRequest(new { success = false, message = "You cannot delete the account currently signed in." });

        // Keep historic service text and dates; remove only the link to the Identity account.
        await records.ClearTechnicianReferenceAsync(CompanyId, user.Id);
        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return BadRequest(new { success = false, message = string.Join(" ", result.Errors.Select(x => x.Description)) });

        return Json(new { success = true, message = "Technician account permanently deleted. Historical service records remain on file.", reload = true });
    }

    private async Task<ApplicationUser?> FindTechnicianAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null || user.CompanyId != CompanyId || !await userManager.IsInRoleAsync(user, AppRoles.Technician)) return null;
        return user;
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest";
    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
