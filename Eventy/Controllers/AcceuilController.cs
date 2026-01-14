using Eventy.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Eventy.Data;
using System.Linq;

namespace Eventy.Controllers
{
    [Authorize(Roles = "Consommateur")]
    public class AcceuilController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public AcceuilController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var _EvenementsAccueils = _context.Evenements
                .Where(e => e.Statut.ToLower() == "accepté")
                .ToList();

            return View(_EvenementsAccueils); // <-- on passe la liste ici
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
