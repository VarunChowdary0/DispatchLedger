using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DispatchLedger.Models;
using Microsoft.Extensions.Options;

namespace DispatchLedger.Controllers;

public class HomeController : Controller
{
    // private readonly IConfiguration _configuration;
    // public HomeController(IConfiguration configuration)
    // {
    //     _configuration = configuration;
    // }
    // public IActionResult Index()
    // {
    //     var name = _configuration["AppSettings:ApplicationName"];
    //     ViewBag.AppName = name;
    //     return View();
    // }


   private readonly AppSettings _settings;
   private readonly ILogger<HomeController> _logger;
   public HomeController(IOptions<AppSettings> options, ILogger<HomeController> logger)
    {
        _settings = options.Value;
        _logger = logger;
    } 
    public IActionResult Index()
    {
        _logger.LogInformation("Using the Index page in HomeController");
        string name = _settings.ApplicationName;
        ViewBag.AppName = name;
        return View();
    }

    public IActionResult Privacy()
    {
        // _logger.LogError("Using the Privacy page in HomeController");
        _logger.LogTrace("Using the Privacy page in HomeController");
        // _logger.LogInformation(Request.Method);
        _logger.LogInformation("Privacy Method:"+HttpContext.Request.Method);
        _logger.LogInformation(Request.Headers.ToString());
        _logger.LogInformation(Request.Cookies.ToString());

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}
