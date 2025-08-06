using System.ComponentModel.DataAnnotations;

namespace ec.com.baseproyect.auth.Models.Security
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "El Nombre de Usuario es obligatorio")]
        [StringLength(32, MinimumLength = 1, ErrorMessage = "El Nombre de usuario debe contener entre 1 y 32 caracteres")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "La Contrasena es obligatoria")]
        [StringLength(32, MinimumLength = 1,ErrorMessage ="La contrasena debe contener entre 1 y 32 caracteres")]
        public string? Password { get; set; }
    }
}
