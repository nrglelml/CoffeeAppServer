using CoffeeApp.API.Entities.Enums;

namespace CoffeeApp.API.DTOs.ReservationDtos
{
    public class CreateReservationDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int PersonCount { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public DateTime CreatedAt { get; set; }

    }
}
