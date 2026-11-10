using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class TechnicianController : Controller
{
    public IActionResult Index() => View(DemoData.Projects);
}
