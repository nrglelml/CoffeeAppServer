using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.SocialMediaDtos
{
    public class CreateSocialMediaDto
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Bağlantı zorunludur.")]
        [Url(ErrorMessage = "Bağlantı http:// veya https:// ile başlamalı.")]
        public string Url { get; set; }

        [Required(ErrorMessage = "İkon zorunludur.")]
        [StringLength(100, ErrorMessage = "İkon en fazla 100 karakter olabilir.")]
        public string Icon { get; set; }
    }
}
