using HVACComply.Models;
using Microsoft.AspNetCore.Mvc;

namespace HVACComply.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // demo navigation only; real authentication is not connected yet
        if (model.Role == "Admin")
            return RedirectToAction("Index", "Admin");

        return RedirectToAction("Index", "Technician");
    }

    [HttpGet]
    public IActionResult Signup() => View(new SignupViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Signup(SignupViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        TempData["Message"] = "Demo signup submitted. Permanent accounts are not connected yet.";
        return RedirectToAction(nameof(Login));
    }
}
