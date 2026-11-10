using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class AdminController : Controller
{
    public IActionResult Index()
    {
        ViewBag.ProjectCount = DemoData.Projects.Count;
        ViewBag.ModelCount = DemoData.AcModels.Count;
        ViewBag.UnitCount = DemoData.Units.Count;
        ViewBag.RecordCount = DemoData.Records.Count;
        ViewBag.OpenCases = DemoData.AttentionCases.Count(x => x.Status == "Needs Admin Review");
        return View();
    }
}
