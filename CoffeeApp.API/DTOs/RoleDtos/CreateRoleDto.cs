using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.RoleDtos
{
    public class CreateRoleDto
    {
        [Required(ErrorMessage = "Rol adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Rol adı en fazla 50 karakter olabilir.")]
        public string RoleName { get; set; }
    }
}
