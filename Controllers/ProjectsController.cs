using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class ProjectsController : Controller
{
    public IActionResult Index() => View(DemoData.Projects);

    [HttpGet]
    public IActionResult Create() => View(new Project());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Project project)
    {
        if (!ModelState.IsValid)
            return View(project);

        project.Id = DemoData.Projects.Max(x => x.Id) + 1;
        DemoData.Projects.Add(project);
        return RedirectToAction(nameof(Index));
    }
}
