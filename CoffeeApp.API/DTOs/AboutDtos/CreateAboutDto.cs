using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.AboutDtos
{
    public class CreateAboutDto
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Hikaye başlığı zorunludur.")]
        [StringLength(150, ErrorMessage = "Hikaye başlığı en fazla 150 karakter olabilir.")]
        public string StoryTitle { get; set; }

        [Required(ErrorMessage = "Hikaye alt başlığı zorunludur.")]
        [StringLength(300, ErrorMessage = "Hikaye alt başlığı en fazla 300 karakter olabilir.")]
        public string StorySubTitle { get; set; }

        [Required(ErrorMessage = "Hikaye metni zorunludur.")]
        [StringLength(2000, ErrorMessage = "Hikaye metni en fazla 2000 karakter olabilir.")]
        public string StoryText { get; set; }

        [Required(ErrorMessage = "Vizyon başlığı zorunludur.")]
        [StringLength(150, ErrorMessage = "Vizyon başlığı en fazla 150 karakter olabilir.")]
        public string VisionTitle { get; set; }

        [Required(ErrorMessage = "Vizyon metni zorunludur.")]
        [StringLength(2000, ErrorMessage = "Vizyon metni en fazla 2000 karakter olabilir.")]
        public string VisionText { get; set; }

        [Required(ErrorMessage = "1. özellik zorunludur.")]
        [StringLength(200, ErrorMessage = "1. özellik en fazla 200 karakter olabilir.")]
        public string Feature1 { get; set; }

        [Required(ErrorMessage = "2. özellik zorunludur.")]
        [StringLength(200, ErrorMessage = "2. özellik en fazla 200 karakter olabilir.")]
        public string Feature2 { get; set; }

        [Required(ErrorMessage = "3. özellik zorunludur.")]
        [StringLength(200, ErrorMessage = "3. özellik en fazla 200 karakter olabilir.")]
        public string Feature3 { get; set; }

        [Required(ErrorMessage = "Görsel zorunludur.")]
        public string ImageUrl { get; set; }
    }
}
