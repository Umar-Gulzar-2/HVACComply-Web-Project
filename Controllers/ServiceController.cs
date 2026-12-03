using HvacComply.Web.Models;
using HvacComply.Web.Hubs;
using Microsoft.AspNetCore.SignalR;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize(Roles = AppRoles.Technician)]
public class ServiceController(
    UserManager<ApplicationUser> userManager,
    IProjectRepository projects,
    IEquipmentRepository equipment,
    IServiceRecordRepository records,
    IHubContext<CompanyNotificationHub> notificationHub,
    IAttentionRepository attention) : BaseController(userManager)
{
    private static readonly string[] AllowedTypes = ["Repair", "Maintenance", "Refrigerant Service", "Replacement"];
    private static readonly string[] Refrigerants = ["R-410A", "R-454B", "R-32", "R-134a", "R-22", "Other"];

    [HttpGet]
    public async Task<IActionResult> Create(string? unitId, string? projectId)
    {
        if (!string.IsNullOrWhiteSpace(projectId)) HttpContext.Session.SetString("LastProjectId", projectId);
        var vm = new ServiceFormViewModel { ProjectId = projectId ?? "", UnitId = unitId ?? "", ServiceDate = DateTime.Today };
        ViewBag.Projects = await projects.GetAllAsync(CompanyId, status: "active");
        ViewBag.ServiceTypes = AllowedTypes;
        ViewBag.Refrigerants = Refrigerants;
        ViewBag.SelectedUnit = string.IsNullOrWhiteSpace(unitId) ? null : await equipment.GetUnitAsync(CompanyId, unitId);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceFormViewModel model)
    {
        ViewBag.Projects = await projects.GetAllAsync(CompanyId, status: "active");
        ViewBag.ServiceTypes = AllowedTypes;
        ViewBag.Refrigerants = Refrigerants;
        var unit = await equipment.GetUnitAsync(CompanyId, model.UnitId);
        var project = await projects.GetByIdAsync(CompanyId, model.ProjectId);
        if (unit is null || project is null || unit.ProjectId != model.ProjectId || unit.Status != "active")
            ModelState.AddModelError(nameof(model.UnitId), "Choose an active appliance at the selected job site.");
        if (!AllowedTypes.Contains(model.Type)) ModelState.AddModelError(nameof(model.Type), "Select a valid service type.");
        if (model.RefrigerantQuantity is < 0) ModelState.AddModelError(nameof(model.RefrigerantQuantity), "Quantity cannot be negative.");

        if (!ModelState.IsValid)
        {
            ViewBag.SelectedUnit = unit;
            return View(model);
        }

        var current = await GetCurrentUserAsync();
        var refrigerantAdded = model.RefrigerantQuantity.GetValueOrDefault() > 0
            ? $"{model.RefrigerantQuantity:0.##} lbs {model.RefrigerantType}"
            : "0 lbs";
        await records.AddAsync(new ServiceRecord
        {
            Id = Guid.NewGuid().ToString("N"), CompanyId = CompanyId, ProjectId = project!.Id,
            UnitNumber = unit!.UnitNumber, ProjectName = project.Name, Type = model.Type,
            ServiceDate = model.ServiceDate, Technician = current?.FullName ?? DisplayName, TechnicianId = current?.Id,
            WorkPerformed = model.WorkPerformed.Trim(), RefrigerantAdded = refrigerantAdded, Notes = model.Notes.Trim()
        });

        var openCases = await attention.CountOpenAsync(CompanyId);
        await notificationHub.Clients.Group($"company:{CompanyId}").SendAsync("CompanyNotification", new
        {
            title = "Service record added",
            message = $"{DisplayName} added a {model.Type.ToLowerInvariant()} record for {unit.UnitNumber}.",
            openCases
        });

        if (model.Type == "Replacement")
        {
            await equipment.SetUnitStatusAsync(CompanyId, unit.UnitNumber, "inactive");
            TempData["Success"] = "Replacement visit saved. Register the new appliance to complete the replacement.";
            return RedirectToAction("Install", "Equipment", new { projectId = project.Id });
        }

        TempData["Success"] = "Service visit saved to the permanent service history.";
        return RedirectToAction("Details", "Units", new { id = unit.Id });
    }
}
