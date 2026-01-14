using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventy.Models
{
    public class Res
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le numéro de téléphone est requis")]
        public string Num { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est requis")]
        public string Prenom { get; set; }

        [Required(ErrorMessage = "Le CIN est requis")]
        public string CIN { get; set; }

        [Required(ErrorMessage = "Le nombre de tickets est requis")]
        [Range(1, 100, ErrorMessage = "Le nombre de tickets doit être entre 1 et 100")]
        public int NombreTicket { get; set; }

        [Required(ErrorMessage = "La date de réservation est requise")]
        [DataType(DataType.Date)]
        public DateTime DateReservation { get; set; }

        [Required(ErrorMessage = "L'état est requis")]
        public string Etat { get; set; }

        // Relation avec Client
        [ForeignKey("Client")]
        public int ClientId { get; set; }
        public virtual Client Client { get; set; }

        // Relation avec Evenement
        [ForeignKey("Evenement")]
        public int EvenementId { get; set; }
        public virtual Evenement Evenement { get; set; }
    }
}

