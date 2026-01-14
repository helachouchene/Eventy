using Microsoft.AspNetCore.Mvc;
using Eventy.Models;
using Eventy.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Eventy.Controllers
{
    public class EvenementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EvenementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /creer-evenement
        [HttpGet("creer-evenement")]
        public IActionResult Create()
        {
            return View("~/Views/Events/Create.cshtml");
        }

        // POST: /creer-evenement
        [HttpPost("creer-evenement")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(Evenement evenement, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await Image.CopyToAsync(ms);
                    evenement.ImageData = ms.ToArray();
                }

                evenement.Statut = "En attente"; // par défaut
                _context.Evenements.Add(evenement);
                await _context.SaveChangesAsync();

                TempData["Success"] = "✅ Événement bien reçu. Attendez l’acceptation de l’administration.";
                return RedirectToAction("Create");
            }

            return View("~/Views/Events/Create.cshtml", evenement);
        }

        // ✅ Action appelée depuis la vue Accueil (pour afficher les événements acceptés)
        public IActionResult _EvenementsAccueil()
        {
            var evenements = _context.Evenements
                .Where(e => e.Statut == "accepté")
                .ToList();

            return PartialView("~/Views/Events/_EvenementsAccueil.cshtml", evenements);
        }

        // ✅ Action pour afficher les détails d'un événement (si tu veux en faire une page séparée)
        public IActionResult Details(int id)
        {
            var evenement = _context.Evenements.FirstOrDefault(e => e.Id == id);
            if (evenement == null)
                return NotFound();

            return View("~/Views/Events/Details.cshtml", evenement);
        }

        // ✅ (Optionnel) Action pour réserver un événement
        [HttpGet]
        public IActionResult Reserver(int id)
        {
            var evenement = _context.Evenements.FirstOrDefault(e => e.Id == id);
            if (evenement == null)
                return NotFound();

            // ici, tu peux afficher un formulaire de réservation
            return View("~/Views/Events/Reserver.cshtml", evenement);
        }

        public IActionResult EvenementsAcceptes()
        {
            // Récupère tous les événements ayant le statut "accepté"
            var evenements = _context.Evenements
                .Where(e => e.Statut == "accepté")
                .ToList();

            // Passe les événements à la vue dans le dossier 'Events'
            return View("~/Views/Events/EvenementsAcceptes.cshtml", evenements); // Vue dans le dossier "Events"
        }

    }
}
