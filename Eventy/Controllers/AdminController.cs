using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventy.Data; // Namespace de ton DbContext
using Eventy.Models; // Namespace où se trouve ton modèle Evenement
using System.Linq;

namespace Eventy.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Dashboard Admin par défaut
        public IActionResult Index()
        {
            return View();
        }

        // Liste des événements en attente
        public IActionResult Attente()
        {
            var evenementsEnAttente = _context.Evenements
                .Where(e => e.Statut == "En attente")
                .ToList();

            return View(evenementsEnAttente);
        }

        // Action pour accepter un événement
        [HttpPost]
        public IActionResult Accepter(int id)
        {
            var evenement = _context.Evenements.FirstOrDefault(e => e.Id == id);
            if (evenement != null)
            {
                evenement.Statut = "Accepté";
                _context.SaveChanges();
            }

            return RedirectToAction("Attente");
        }

        // Action pour refuser un événement
        [HttpPost]
        public IActionResult Refuser(int id)
        {
            var evenement = _context.Evenements.FirstOrDefault(e => e.Id == id);
            if (evenement != null)
            {
                evenement.Statut = "Refusé";
                _context.SaveChanges();
            }

            return RedirectToAction("Attente");
        }
        // Liste des événements acceptés
        public IActionResult Acceptes()
        {
            var evenementsAcceptes = _context.Evenements
                .Where(e => e.Statut == "Accepté")
                .ToList();

            return View(evenementsAcceptes);
        }

    }
}
