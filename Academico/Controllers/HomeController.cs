using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Academico.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Message"] = "Seja bem-vindo as definições de politica de privacidade de nossa instituição!";
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Title"] = "Contato";
            ViewData["Message"] = "Sua página de contato.";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
