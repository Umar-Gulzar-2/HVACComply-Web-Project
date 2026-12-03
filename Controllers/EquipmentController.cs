using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize]
public class EquipmentController(
    UserManager<ApplicationUser> userManager,
    IEquipmentRepository equipment,
    IProjectRepository projects,
    IServiceRecordRepository records) : BaseController(userManager)
{
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Models()
    {
        return View(new ModelsPageViewModel { Models = (await equipment.GetModelsAsync(CompanyId)).ToList() });
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddModel(ModelFormViewModel model)
    {
        if (!ModelState.IsValid) return Json(new { success = false, message = "Enter a manufacturer and model." });
        await equipment.AddModelAsync(new AcModel
        {
            Id = Guid.NewGuid().ToString("N"), CompanyId = CompanyId,
            Manufacturer = model.Manufacturer.Trim(), Model = model.Model.Trim(),
            EquipmentType = model.EquipmentType, Capacity = model.Capacity.Trim(), Status = "active"
        });
        return Json(new { success = true, message = "AC model added.", redirectUrl = Url.Action(nameof(Models)) });
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    public async Task<IActionResult> EditModel(string id)
    {
        var model = await equipment.GetModelAsync(CompanyId, id);
        if (model is null) return NotFound();
        return View("ModelForm", new ModelFormViewModel
        {
            Id = model.Id, Manufacturer = model.Manufacturer, Model = model.Model,
            EquipmentType = model.EquipmentType, Capacity = model.Capacity
        });
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditModel(ModelFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            if (IsAjax()) return BadRequest(new { success = false, message = "Enter a manufacturer, model and equipment type." });
            return View("ModelForm", model);
        }
        var existing = await equipment.GetModelAsync(CompanyId, model.Id ?? "");
        if (existing is null) return NotFound();
        existing.Manufacturer = model.Manufacturer.Trim();
        existing.Model = model.Model.Trim();
        existing.EquipmentType = model.EquipmentType.Trim();
        existing.Capacity = model.Capacity.Trim();
        await equipment.UpdateModelAsync(existing);
        if (IsAjax()) return Json(new { success = true, message = "AC model updated.", redirectUrl = Url.Action(nameof(Models)) });
        TempData["Success"] = "AC model updated.";
        return RedirectToAction(nameof(Models));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteModel(string id)
    {
        var model = await equipment.GetModelAsync(CompanyId, id);
        if (model is null) return NotFound();
        var deleted = await equipment.DeleteModelAsync(CompanyId, id);
        if (!deleted) return NotFound();
        if (IsAjax()) return Json(new { success = true, message = "AC model and its installed units, service history, and attention cases were permanently deleted.", reload = true });
        TempData["Success"] = "AC model and related records permanently deleted.";
        return RedirectToAction(nameof(Models));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleModel(string id)
    {
        var model = await equipment.GetModelAsync(CompanyId, id);
        if (model is null) return NotFound();
        var status = model.Status == "active" ? "inactive" : "active";
        await equipment.SetModelStatusAsync(CompanyId, id, status);
        return Json(new { success = true, status, message = status == "active" ? "Model reactivated." : "Model deactivated." });
    }

    [HttpGet]
    public async Task<IActionResult> UnitsByProject(string projectId)
    {
        var items = await equipment.GetUnitsAsync(CompanyId, projectId, activeOnly: true);
        return Json(items.Select(x => new { id = x.Id, unitNumber = x.UnitNumber, label = $"{x.UnitNumber} · {x.Manufacturer} {x.ModelName}", serialNumber = x.SerialNumber }));
    }

    [Authorize(Roles = AppRoles.Technician)]
    [HttpGet]
    public async Task<IActionResult> Install(string? projectId)
    {
        projectId ??= HttpContext.Session.GetString("LastProjectId");
        if (!string.IsNullOrWhiteSpace(projectId)) HttpContext.Session.SetString("LastProjectId", projectId);
        var vm = new InstallUnitViewModel
        {
            ProjectId = projectId ?? "",
            Projects = (await projects.GetAllAsync(CompanyId, status: "active")).ToList(),
            Models = (await equipment.GetModelsAsync(CompanyId, activeOnly: true)).ToList(),
            InstallDate = DateTime.Today
        };
        return View(vm);
    }

    [Authorize(Roles = AppRoles.Technician)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Install(InstallUnitViewModel model)
    {
        model.Projects = (await projects.GetAllAsync(CompanyId, status: "active")).ToList();
        model.Models = (await equipment.GetModelsAsync(CompanyId, activeOnly: true)).ToList();
        if (!ModelState.IsValid) return View(model);

        var project = await projects.GetByIdAsync(CompanyId, model.ProjectId);
        var acModel = await equipment.GetModelAsync(CompanyId, model.ModelId);
        if (project is null || project.Status != "active" || acModel is null || acModel.Status != "active")
        {
            ModelState.AddModelError(string.Empty, "Choose an active job site and an active AC model.");
            return View(model);
        }

        HttpContext.Session.SetString("LastProjectId", project.Id);
        var sequence = await equipment.GetNextUnitSequenceAsync(CompanyId, DateTime.Today.Year);
        var unitNumber = $"HVAC-{DateTime.Today.Year}-{sequence:0000}";
        var unit = new AcUnit
        {
            Id = Guid.NewGuid().ToString("N"), UnitNumber = unitNumber, CompanyId = CompanyId,
            ProjectId = project.Id, ProjectName = project.Name, ModelId = acModel.Id,
            Manufacturer = acModel.Manufacturer, ModelName = acModel.Model, EquipmentType = acModel.EquipmentType,
            SerialNumber = model.SerialNumber.Trim(), InstallDate = model.InstallDate,
            Refrigerant = model.Refrigerant, FullCharge = model.FullCharge.Trim(), Status = "active"
        };
        await equipment.AddUnitAsync(unit);

        var user = await GetCurrentUserAsync();
        await records.AddAsync(new ServiceRecord
        {
            Id = Guid.NewGuid().ToString("N"), CompanyId = CompanyId, ProjectId = project.Id,
            UnitNumber = unitNumber, ProjectName = project.Name, Type = "Installation",
            ServiceDate = model.InstallDate, Technician = user?.FullName ?? DisplayName, TechnicianId = user?.Id,
            WorkPerformed = $"First-time installation — {acModel.Manufacturer} {acModel.Model} {acModel.EquipmentType.ToLowerInvariant()} commissioned and registered as {unitNumber}.",
            RefrigerantAdded = "—", Notes = $"Nameplate charge {model.FullCharge} {model.Refrigerant}. Recorded on the appliance, not added during a service visit."
        });
        TempData["Success"] = $"Unit {unitNumber} installed and commissioning record saved.";
        return RedirectToAction("Details", "Units", new { id = unit.Id });
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest";

}
