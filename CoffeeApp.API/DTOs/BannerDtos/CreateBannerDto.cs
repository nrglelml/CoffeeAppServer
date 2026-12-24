using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.BannerDtos
{
    public class CreateBannerDto
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Alt başlık zorunludur.")]
        [StringLength(200, ErrorMessage = "Alt başlık en fazla 200 karakter olabilir.")]
        public string SubTitle { get; set; }

        [Required(ErrorMessage = "Alt metin zorunludur.")]
        [StringLength(200, ErrorMessage = "Alt metin en fazla 200 karakter olabilir.")]
        public string BottomText { get; set; }

        [Required(ErrorMessage = "Görsel zorunludur.")]
        public string ImageUrl { get; set; }
    }
}
