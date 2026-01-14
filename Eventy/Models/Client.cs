namespace Eventy.Models
{
    public class Client
    {
        public int Id { get; set; } 
        public string Nom { get; set; } 
        public string Prenom { get; set; } 
        public int Age { get; set; } 
        public string Fonction { get; set; } 
        public bool Actif { get; set; } 
        public int NbReservations { get; set; } 

        // Relation avec les réservations
        public ICollection<Reservation> Reservations { get; set; }
    }
}
