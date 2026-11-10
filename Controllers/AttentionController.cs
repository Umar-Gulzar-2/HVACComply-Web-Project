using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class AttentionController : Controller
{
    public IActionResult Index() => View(DemoData.AttentionCases);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Close(int id, string adminDecision)
    {
        var item = DemoData.AttentionCases.FirstOrDefault(x => x.Id == id);
        if (item == null)
            return NotFound();

        item.Status = "Closed";
        item.AdminDecision = adminDecision ?? "";
        return RedirectToAction(nameof(Index));
    }
}
