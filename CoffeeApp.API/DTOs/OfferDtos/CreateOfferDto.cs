using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.OfferDtos
{
    public class CreateOfferDto
    {
        [Required(ErrorMessage = "Kampanya tipi zorunludur.")]
        [StringLength(50, ErrorMessage = "Kampanya tipi en fazla 50 karakter olabilir.")]
        public string Type { get; set; }

        [Required(ErrorMessage = "İndirim metni zorunludur.")]
        [StringLength(50, ErrorMessage = "İndirim metni en fazla 50 karakter olabilir.")]
        public string DiscountText { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string Description { get; set; }

        [StringLength(200, ErrorMessage = "1. özellik en fazla 200 karakter olabilir.")]
        public string? Feature1 { get; set; }

        [StringLength(200, ErrorMessage = "2. özellik en fazla 200 karakter olabilir.")]
        public string? Feature2 { get; set; }

        [StringLength(200, ErrorMessage = "3. özellik en fazla 200 karakter olabilir.")]
        public string? Feature3 { get; set; }
    }
}
