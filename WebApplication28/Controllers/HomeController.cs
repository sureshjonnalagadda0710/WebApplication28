using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication28.Models;

namespace WebApplication28.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;// Inject IConfiguration

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)// Modify constructor to accept IConfiguration
        {
            _logger = logger;
            _configuration = configuration;// Assign injected IConfiguration
        }

        public IActionResult Index()
        {
            ViewBag.Connection = _configuration["ConnectionStrings"];// Access configuration value
            return View();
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
}
