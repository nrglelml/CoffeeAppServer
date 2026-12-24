using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.UserDtos
{
    public class LoginUserDto
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Password { get; set; }
    }
}
