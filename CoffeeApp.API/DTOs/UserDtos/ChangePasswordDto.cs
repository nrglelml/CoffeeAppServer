using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.UserDtos
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        public string NewPassword { get; set; }
    }
}
