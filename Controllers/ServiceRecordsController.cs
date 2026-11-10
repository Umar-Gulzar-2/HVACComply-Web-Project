using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class ServiceRecordsController : Controller
{
    public IActionResult Index() => View(DemoData.Records.OrderByDescending(x => x.ServiceDate).ToList());

    [HttpGet]
    public IActionResult Create(int? unitId)
    {
        ViewBag.Units = DemoData.Units;
        var record = new ServiceRecord();
        if (unitId.HasValue)
            record.UnitId = unitId.Value;
        return View(record);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ServiceRecord record)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Units = DemoData.Units;
            return View(record);
        }

        var unit = DemoData.Units.FirstOrDefault(x => x.Id == record.UnitId);
        if (unit == null)
        {
            ModelState.AddModelError("UnitId", "Select a valid AC unit.");
            ViewBag.Units = DemoData.Units;
            return View(record);
        }

        record.Id = DemoData.Records.Max(x => x.Id) + 1;
        record.ProjectId = unit.ProjectId;
        record.TechnicianName = "Demo Technician";
        DemoData.Records.Add(record);

        if (record.RefrigerantAdded > 0)
        {
            DemoData.AttentionCases.Add(new AttentionCase
            {
                Id = DemoData.AttentionCases.Max(x => x.Id) + 1,
                UnitId = unit.Id,
                UnitName = unit.SerialNumber,
                Reason = "Refrigerant addition submitted. Admin review is required."
            });
        }

        return RedirectToAction(nameof(Index));
    }
}
