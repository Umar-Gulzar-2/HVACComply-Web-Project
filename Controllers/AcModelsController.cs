using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class AcModelsController : Controller
{
    public IActionResult Index() => View(DemoData.AcModels);

    [HttpGet]
    public IActionResult Create() => View(new AcModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AcModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.Id = DemoData.AcModels.Max(x => x.Id) + 1;
        DemoData.AcModels.Add(model);
        return RedirectToAction(nameof(Index));
    }
}
