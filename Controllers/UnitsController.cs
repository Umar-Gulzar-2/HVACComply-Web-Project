using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class UnitsController : Controller
{
    public IActionResult Index(int? projectId)
    {
        var units = DemoData.Units.AsEnumerable();
        if (projectId.HasValue)
            units = units.Where(x => x.ProjectId == projectId.Value);

        ViewBag.Projects = DemoData.Projects;
        ViewBag.AcModels = DemoData.AcModels;
        return View(units.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Projects = DemoData.Projects;
        ViewBag.AcModels = DemoData.AcModels;
        return View(new AcUnit());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AcUnit unit)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Projects = DemoData.Projects;
            ViewBag.AcModels = DemoData.AcModels;
            return View(unit);
        }

        unit.Id = DemoData.Units.Max(x => x.Id) + 1;
        DemoData.Units.Add(unit);
        return RedirectToAction(nameof(Index), new { projectId = unit.ProjectId });
    }

    public IActionResult Details(int id)
    {
        var unit = DemoData.Units.FirstOrDefault(x => x.Id == id);
        if (unit == null)
            return NotFound();

        ViewBag.Project = DemoData.Projects.FirstOrDefault(x => x.Id == unit.ProjectId);
        ViewBag.AcModel = DemoData.AcModels.FirstOrDefault(x => x.Id == unit.AcModelId);
        ViewBag.Records = DemoData.Records.Where(x => x.UnitId == id).OrderByDescending(x => x.ServiceDate).ToList();
        return View(unit);
    }
}
