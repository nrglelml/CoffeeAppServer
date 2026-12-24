using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.TestimonialDtos
{
    public class CreateTestimonialDto
    {
        [Required(ErrorMessage = "Müşteri adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Müşteri adı en fazla 100 karakter olabilir.")]
        public string ClientName { get; set; }

        [StringLength(100, ErrorMessage = "Meslek en fazla 100 karakter olabilir.")]
        public string? Profession { get; set; }

        [Required(ErrorMessage = "Yorum zorunludur.")]
        [StringLength(500, ErrorMessage = "Yorum en fazla 500 karakter olabilir.")]
        public string Comment { get; set; }

        [Required(ErrorMessage = "Görsel zorunludur.")]
        public string ImageUrl { get; set; }
    }
}
