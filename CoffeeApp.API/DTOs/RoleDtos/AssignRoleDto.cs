using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.RoleDtos
{
    public class AssignRoleDto
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Rol adı zorunludur.")]
        public string RoleName { get; set; }
    }
}
