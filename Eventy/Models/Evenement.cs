using System;
using System.ComponentModel.DataAnnotations;

namespace Eventy.Models
{
    public class Evenement
    {
        public int Id { get; set; }

        [Required]
        public string Titre { get; set; }

        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Lieu { get; set; }

        [Required]
        public string Description { get; set; }

        [Display(Name = "Nombre Ticket")]
        public int NombreTicket { get; set; }


        [Required]
        [Range(0, double.MaxValue)]
        public decimal Prix { get; set; }

        public byte[]? ImageData { get; set; } // Pour l’image

        public string Statut { get; set; } = "En attente";
    }
}
