using CoffeeApp.API.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.ReservationDtos
{
    public class UpdateReservationDto
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [StringLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; }

        [Range(1, 20, ErrorMessage = "Kişi sayısı 1-20 arasında olmalı.")]
        public int PersonCount { get; set; }

        public DateTime ReservationDate { get; set; }

        [EnumDataType(typeof(ReservationStatus), ErrorMessage = "Geçersiz rezervasyon durumu.")]
        public ReservationStatus Status { get; set; }
    }
}
