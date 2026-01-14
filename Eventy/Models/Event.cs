namespace Eventy.Models
{
    public class Event
    {
        public int Id { get; set; } 
        public string Titre { get; set; } 
        public DateTime Date { get; set; } 
        public string Lieu { get; set; } 
        public string Description { get; set; } 
        public string Etat { get; set; } 
        public decimal Prix { get; set; } 
        public string Type { get; set; } 
        public string Statut { get; set; } 

        // Relation avec les réservations
        public ICollection<Reservation> Reservations { get; set; }
    }
}
