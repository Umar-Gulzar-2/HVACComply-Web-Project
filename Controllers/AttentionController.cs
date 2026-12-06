using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using HvacComply.Web.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Technician)]
public class AttentionController(UserManager<ApplicationUser> userManager, IAttentionRepository attention, IHubContext<ReviewHub> reviewHub)
    : BaseController(userManager)
{
    public async Task<IActionResult> Index(string filter = "open")
    {
        var status = filter is "open" or "resolved" ? filter : "all";
        var items = await attention.GetAllAsync(CompanyId, status);
        return View(new AttentionPageViewModel { Cases = items.ToList(), Filter = status });
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(string id)
    {
        await attention.ResolveAsync(CompanyId, id);
        await reviewHub.Clients.Group($"company:{CompanyId}:admins")
            .SendAsync("ReviewUpdated", new { title = "Review queue updated", message = "A service case was marked as resolved." });
        return Json(new { success = true, message = "Case marked as resolved." });
    }
}
