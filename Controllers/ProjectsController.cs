using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class ProjectsController(
    UserManager<ApplicationUser> userManager,
    IProjectRepository projects) : BaseController(userManager)
{
    public async Task<IActionResult> Index(string? q, string? status = null)
    {
        // Session remembers the last project status filter for this browser session.
        status ??= HttpContext.Session.GetString("projects.status") ?? "all";
        status = status is "all" or "active" or "inactive" ? status : "all";
        HttpContext.Session.SetString("projects.status", status);
        var list = await projects.GetAllAsync(CompanyId, q, status);
        return View(new ProjectsPageViewModel { Projects = list.ToList(), Query = q ?? "", Status = status });
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new ProjectFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectFormViewModel model)
    {
        if (!ModelState.IsValid) return Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest"
            ? Json(new { success = false, message = "Please complete the required fields." })
            : View("Form", model);

        var project = new Project
        {
            Id = Guid.NewGuid().ToString("N"), CompanyId = CompanyId,
            Name = model.Name.Trim(), Address = model.Address.Trim(), Contact = model.Contact.Trim(), Status = "active"
        };
        await projects.AddAsync(project);
        if (Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest") return Json(new { success = true, message = "Site added.", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var project = await projects.GetByIdAsync(CompanyId, id);
        if (project is null) return NotFound();
        return View("Form", new ProjectFormViewModel { Id = project.Id, Name = project.Name, Address = project.Address, Contact = project.Contact });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProjectFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        var project = await projects.GetByIdAsync(CompanyId, model.Id ?? "");
        if (project is null) return NotFound();
        project.Name = model.Name.Trim(); project.Address = model.Address.Trim(); project.Contact = model.Contact.Trim();
        await projects.UpdateAsync(project);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var project = await projects.GetByIdAsync(CompanyId, id);
        if (project is null) return NotFound();
        var deleted = await projects.DeleteAsync(CompanyId, id);
        if (!deleted) return NotFound();
        if (Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest")
            return Json(new { success = true, message = "Project and its related equipment, service history, and attention cases were permanently deleted.", reload = true });
        TempData["Success"] = "Project and its related records permanently deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        var project = await projects.GetByIdAsync(CompanyId, id);
        if (project is null) return NotFound();
        var status = project.Status == "active" ? "inactive" : "active";
        await projects.SetStatusAsync(CompanyId, id, status);
        return Json(new { success = true, status, message = status == "active" ? "Site reactivated." : "Site deactivated." });
    }
}
