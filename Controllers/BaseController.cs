using HvacComply.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

public abstract class BaseController(UserManager<ApplicationUser> userManager) : Controller
{
    protected string CompanyId => User.FindFirst("company_id")?.Value ?? "";
    protected string CurrentUserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";

    protected Task<ApplicationUser?> GetCurrentUserAsync() => userManager.GetUserAsync(User);

    protected string DisplayName => User.FindFirst("full_name")?.Value ?? User.Identity?.Name ?? "User";
}
