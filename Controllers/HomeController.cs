using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Error() => View();
}
