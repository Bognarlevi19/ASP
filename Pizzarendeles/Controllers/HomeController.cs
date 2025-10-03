using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pizzarendeles.Models;

namespace Pizzarendeles.Controllers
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
        [HttpGet]
        public ViewResult Ujrendeles()
        {
            return View();
        }
        [HttpPost]
        public ViewResult Ujrendeles(Pizzaadatok pa)
        {
            if (ModelState.IsValid)
            {
                Repository.AddResponse(pa);
                return View("Koszonooldal", pa);
            }
            return View();
        }
        public ViewResult Rendeleseklistazasa()
        {
            return View();
        }
    }
}
