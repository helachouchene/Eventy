using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Eventy.Models
{
    public class Partner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom commercial est requis")]
        [Display(Name = "Nom commercial")]
        public string NomCommercial { get; set; }

        [Required(ErrorMessage = "L'adresse est requise")]
        public string Adresse { get; set; }

        [Required(ErrorMessage = "Le capital social est requis")]
        [Display(Name = "Capital social")]
        [DataType(DataType.Currency)]
        public decimal CapitalSocial { get; set; }

        public string Image { get; set; }

        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; }

        // ID de l'utilisateur (partenaire) connecté
        public string UserId { get; set; }

        // Navigation property - Relation many-to-many avec les événements
        public virtual ICollection<Evenement> Evenements { get; set; }
    }
}