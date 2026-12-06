using Microsoft.AspNetCore.Mvc;

namespace HvacComply.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Dashboard")
        : RedirectToAction("Login", "Account");

    public IActionResult Error() => View();
}
