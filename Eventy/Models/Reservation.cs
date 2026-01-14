using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventy.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateReservation { get; set; } = DateTime.Now;

        [Required]
        public string Etat { get; set; } = "En attente";

        [Required]
        [StringLength(50)]
        public string Num { get; set; }

        // Clé étrangère vers l'utilisateur connecté (Client)
        [Required]
        public string ClientId { get; set; }

        [ForeignKey("ClientId")]
        public IdentityUser? Client { get; set; }

        [Required]
        public int NombreTicket { get; set; }

        [StringLength(100)]
        public string? Nom { get; set; }

        [StringLength(100)]
        public string? Prenom { get; set; }

        [StringLength(20)]
        public string? CIN { get; set; }

        // Clé étrangère vers l'événement
        [Required]
        public int EvenementId { get; set; }

        [ForeignKey("EvenementId")]
        public virtual Evenement? Evenement { get; set; }
    }
}
