using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize]
public class UnitsController(
    UserManager<ApplicationUser> userManager,
    IEquipmentRepository equipment,
    IServiceRecordRepository records) : BaseController(userManager)
{
    public async Task<IActionResult> Details(string id)
    {
        var unit = await equipment.GetUnitAsync(CompanyId, id);
        if (unit is null) return NotFound();
        var history = await records.GetForUnitAsync(CompanyId, unit.UnitNumber);
        ViewBag.History = history;
        return View(unit);
    }
}
