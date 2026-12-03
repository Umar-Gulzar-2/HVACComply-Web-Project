using HvacComply.Web.Models;
using HvacComply.Web.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using HvacComply.Web.Repositories.Interfaces;
using HvacComply.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Technician)]
public class AttentionController(
    UserManager<ApplicationUser> userManager,
    IAttentionRepository attention,
    IHubContext<CompanyNotificationHub> notificationHub,
    IMemoryCache cache) : BaseController(userManager)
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
        cache.Remove($"open-attention:{CompanyId}");
        var openCases = await attention.CountOpenAsync(CompanyId);
        await notificationHub.Clients.Group($"company:{CompanyId}").SendAsync("CompanyNotification", new { title = "Attention case updated", message = "An attention case was resolved.", openCases });
        return Json(new { success = true, message = "Case marked as resolved." });
    }
}
