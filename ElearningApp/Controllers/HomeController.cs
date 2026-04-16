using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ElearningApp.Models;

namespace ElearningApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Dashboard()
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
            return RedirectToAction("Login", "Account");

        ViewBag.Role = HttpContext.Session.GetString("Role");

        return View();
    }
}
