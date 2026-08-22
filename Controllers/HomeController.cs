using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebCatalago.Models;

namespace WebCatalago.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult AgregarAuto()
    {return View();
        
    }public IActionResult MostrarAuto()
    {return View();
        
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
