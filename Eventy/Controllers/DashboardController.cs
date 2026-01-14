using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eventy.Models; // adapte selon ton projet
using Eventy.Data;

namespace Eventy.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Compter les clients (tous sauf Admin)
            var clientCount = await (from user in _context.Users
                                     join userRole in _context.UserRoles on user.Id equals userRole.UserId
                                     join role in _context.Roles on userRole.RoleId equals role.Id
                                     where role.Name != "Admin"
                                     select user).CountAsync();

            // Compter les partenaires
            var partnerCount = await (from user in _context.Users
                                      join userRole in _context.UserRoles on user.Id equals userRole.UserId
                                      join role in _context.Roles on userRole.RoleId equals role.Id
                                      where role.Name == "Partenaire"
                                      select user).CountAsync();

            // Compter les réservations acceptées
            var reservationAcceptedCount = await _context.Reservations
                .Where(r => r.Etat == "Acceptée")
                .CountAsync();

            // Compter les événements acceptés
            var eventAcceptedCount = await _context.Evenements
                .Where(e => e.Statut == "Accepté")
                .CountAsync();

            // Passer les résultats à la vue
            ViewBag.ClientCount = clientCount;
            ViewBag.PartnerCount = partnerCount;
            ViewBag.ReservationAcceptedCount = reservationAcceptedCount;
            ViewBag.EventAcceptedCount = eventAcceptedCount;

            return View();
        }
    }
}
