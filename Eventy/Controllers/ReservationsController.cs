using Microsoft.AspNetCore.Mvc;
using Eventy.Models;
using Eventy.Data;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Eventy.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReservationsController> _logger;
        private readonly UserManager<IdentityUser> _userManager;

        public ReservationsController(
            ApplicationDbContext context,
            ILogger<ReservationsController> logger,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }

        // GET: /creer-reservation?evenementId=5
        [HttpGet("creer-reservation")]
        public IActionResult Create(int evenementId)
        {
            _logger.LogInformation($"Création d'une réservation pour l'événement {evenementId}");

            var evenement = _context.Evenements.FirstOrDefault(e => e.Id == evenementId);
            if (evenement == null)
            {
                TempData["Error"] = "L'événement demandé n'existe pas.";
                return RedirectToAction("Index", "Acceuil");
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var reservation = new Reservation
            {
                EvenementId = evenementId,
                DateReservation = DateTime.Now,
                Etat = "En attente",
                ClientId = userId
            };

            return View("~/Views/Reservations/Create.cshtml", reservation);
        }

        // POST: /creer-reservation
        [HttpPost("creer-reservation")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            _logger.LogInformation($"Tentative de création de réservation reçue pour l'événement {reservation.EvenementId}");

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                reservation.ClientId = userId;
                _logger.LogInformation($"Associé à l'utilisateur: {userId}");
            }

            if (reservation.EvenementId <= 0)
            {
                ModelState.AddModelError("EvenementId", "L'ID de l'événement est requis.");
                _logger.LogWarning("EvenementId manquant ou invalide");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Erreurs de validation détectées:");
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        _logger.LogWarning($"- Champ: {state.Key}, Erreur: {error.ErrorMessage}");
                    }
                }

                TempData["Error"] = "Veuillez corriger les erreurs dans le formulaire.";
                return View("~/Views/Reservations/Create.cshtml", reservation);
            }

            try
            {
                var evenement = await _context.Evenements.FindAsync(reservation.EvenementId);
                if (evenement == null)
                {
                    ModelState.AddModelError("EvenementId", "L'événement spécifié n'existe pas.");
                    return View("~/Views/Reservations/Create.cshtml", reservation);
                }

                reservation.Etat = "En attente";
                if (reservation.DateReservation == default)
                {
                    reservation.DateReservation = DateTime.Now;
                }

                if (string.IsNullOrEmpty(reservation.Num))
                {
                    reservation.Num = $"RES-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}";
                }

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Merci ! Demande réussie. Consultez votre SMS dès la confirmation, ID: {reservation.Id}");
                TempData["Success"] = "✅ Merci ! Demande réussie. Consultez votre SMS dès la confirmation";

                return RedirectToAction("Create", "Reservations");
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError($"Erreur lors de la mise à jour de la base de données: {ex.Message}");
                _logger.LogError($"Inner Exception: {ex.InnerException?.Message}");
                ModelState.AddModelError("", "Une erreur est survenue lors de l'enregistrement de la réservation.");
                TempData["Error"] = "❌ Erreur lors de l'enregistrement de la réservation.";
                return View("~/Views/Reservations/Create.cshtml", reservation);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Une erreur inattendue est survenue: {ex.Message}");
                TempData["Error"] = "❌ Une erreur inattendue est survenue.";
                return View("~/Views/Reservations/Create.cshtml", reservation);
            }
        }

        // Affiche les réservations en attente
        public async Task<IActionResult> Attente()
        {
            var reservationsAttente = await _context.Reservations
                .Where(r => r.Etat == "En attente")
                .Include(r => r.Evenement)
                .Include(r => r.Client)
                .ToListAsync();
            return View(reservationsAttente);
        }

        // Affiche les réservations acceptées
        public async Task<IActionResult> Acceptes()
        {
            var reservationsAcceptees = await _context.Reservations
                .Where(r => r.Etat == "Acceptée")
                .Include(r => r.Evenement)
                .Include(r => r.Client)
                .ToListAsync();
            return View(reservationsAcceptees);
        }

        // Action pour confirmer une réservation
        [HttpPost]
        public async Task<IActionResult> Confirmer(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                reservation.Etat = "Acceptée";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Attente");
        }

        // Action pour refuser une réservation
        [HttpPost]
        public async Task<IActionResult> Refuser(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                reservation.Etat = "Refusée";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Attente");
        }

        // Admin: Voir toutes les réservations
        public IActionResult Index()
        {
            var reservations = _context.Reservations
                .Include(r => r.Evenement)
                .Include(r => r.Client)
                .ToList();
            return View("~/Views/Reservations/Index.cshtml", reservations);
        }

        // Client: Voir ses propres réservations
        [HttpGet("mes-reservations")]
        public IActionResult MesReservations()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var reservations = _context.Reservations
                .Where(r => r.ClientId == userId)
                .Include(r => r.Evenement)
                .ToList();

            return View("~/Views/Reservations/MesReservations.cshtml", reservations);
        }
    }
}
