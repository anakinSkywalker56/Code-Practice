using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserManagementSystem.Models;

namespace UserManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CompanyDBContext companyDBContext;

        public HomeController(ILogger<HomeController> logger, CompanyDBContext companyDBContext)
        {
            _logger = logger;
            this.companyDBContext = companyDBContext;
        }

        public IActionResult Index()
        {
            var user = companyDBContext.Users.FirstOrDefault();
            return View(user);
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
