using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.ServiceDtos
{
    public class CreateServiceDto
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "İkon zorunludur.")]
        [StringLength(100, ErrorMessage = "İkon en fazla 100 karakter olabilir.")]
        public string Icon { get; set; }

        [Required(ErrorMessage = "Görsel zorunludur.")]
        public string ImageUrl { get; set; }
    }
}
