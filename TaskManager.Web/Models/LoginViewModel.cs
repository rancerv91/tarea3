using System.ComponentModel.DataAnnotations;

namespace TaskManager.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "El usuario es obligatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 50 caracteres")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "La contraseña debe tener al menos 4 caracteres")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
