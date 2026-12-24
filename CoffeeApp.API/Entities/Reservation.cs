namespace CoffeeApp.API.Entities
{
    public enum ReservationStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }
    public class Reservation
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int PersonCount { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public DateTime CreatedAt { get; set; }
        
    }
}
