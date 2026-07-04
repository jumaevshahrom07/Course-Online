using Microsoft.AspNetCore.Mvc;
using MvcApp.Models;

namespace MvcApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Error()
    {
        ViewData["Title"] = "Error";
        return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
    }
}
