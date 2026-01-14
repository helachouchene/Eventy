using Eventy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Eventy.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.IO;

namespace Eventy.Controllers
{
    [Authorize(Roles = "Partenaire")] // Restriction d'accès aux utilisateurs avec le rôle "Partenaire"
    public class PartnersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PartnersController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

      

        // Page d'accueil du partenaire
        public async Task<IActionResult> PartAcc()
        {
            var evenements = await _context.Evenements.ToListAsync(); // Récupérer tous les événements
            return View(evenements);
        }

        // Afficher les sponsorisations du partenaire connecté
        public async Task<IActionResult> MesSponsor()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            // Récupérer les partenaires liés à l'utilisateur connecté
            var partners = await _context.Partners
                .Where(p => p.UserId == user.Id)
                .Include(p => p.Evenements)
                .ToListAsync();

            return View(partners);
        }

        // Action pour sponsoriser un événement
        [HttpPost]
        public async Task<IActionResult> Sponsoriser(int EvenementId, string NomCommercial, string Adresse, decimal CapitalSocial, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                var evenement = await _context.Evenements.FindAsync(EvenementId);
                if (evenement == null)
                {
                    return NotFound();
                }

                var user = await _userManager.GetUserAsync(User);
                string fileName = null;

                // Traitement de l'image si elle existe
                if (Image != null && Image.Length > 0)
                {
                    // Générer un nom de fichier unique
                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);

                    // Créer le répertoire s'il n'existe pas
                    Directory.CreateDirectory(Path.Combine(_webHostEnvironment.WebRootPath, "uploads"));

                    // Sauvegarder l'image sur le serveur
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await Image.CopyToAsync(fileStream);
                    }
                }

                // Création d'un nouveau partenaire
                var partner = new Partner
                {
                    NomCommercial = NomCommercial,
                    Adresse = Adresse,
                    CapitalSocial = CapitalSocial,
                    Image = fileName,
                    UserId = user.Id,
                    DateCreation = DateTime.Now
                };

                // Ajouter le partenaire à la base de données
                _context.Partners.Add(partner);
                await _context.SaveChangesAsync();

                // Associer ce partenaire à l'événement
                partner.Evenements = new List<Evenement> { evenement };
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Votre sponsorisation a été enregistrée avec succès !";
                return RedirectToAction("PartAcc");
            }

            // Si le modèle est invalide, retourner à la page d'accueil avec les événements
            var evenements = await _context.Evenements.ToListAsync();
            return View("PartAcc", evenements);
        }
        // Action Index pour afficher tous les partenaires
        // Action Index pour afficher tous les partenaires
        [AllowAnonymous]
        [Authorize(Roles = "Admin,Partenaire")]// ou [Authorize(Roles = "Admin,Partenaire")] si vous voulez restreindre aux rôles spécifiques
        public async Task<IActionResult> Index()
        {
            // Récupérer tous les partenaires de la base de données
            var partners = await _context.Partners
                .Include(p => p.Evenements)  // Inclure les événements associés si nécessaire
                .ToListAsync();

            // Ne gardez que cette ligne de retour, supprimez le RedirectToAction
            return View(partners); // Retourner la vue avec la liste des partenaires
        }
        // Déconnexion
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            // Rediriger vers la page de déconnexion Identity
            return RedirectToPage("/Account/Logout", new { area = "Identity" });
        }
    }
}