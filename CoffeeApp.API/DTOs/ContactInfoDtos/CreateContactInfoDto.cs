using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.ContactInfoDtos
{
    public class CreateContactInfoDto
    {
        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [StringLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Telefon zorunludur.")]
        [StringLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Harita adresi zorunludur.")]
        [Url(ErrorMessage = "Harita adresi http:// veya https:// ile başlamalı.")]
        public string MapUrl { get; set; }

        [Required(ErrorMessage = "Takip metni zorunludur.")]
        [StringLength(300, ErrorMessage = "Takip metni en fazla 300 karakter olabilir.")]
        public string FollowText { get; set; }

        [Required(ErrorMessage = "Bülten metni zorunludur.")]
        [StringLength(300, ErrorMessage = "Bülten metni en fazla 300 karakter olabilir.")]
        public string NewsletterText { get; set; }
    }
}
