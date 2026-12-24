using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.SubscriberDtos
{
    public class CreateSubscriberDto
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [StringLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; }
    }
}
