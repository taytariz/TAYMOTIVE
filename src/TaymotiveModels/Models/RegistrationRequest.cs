
using System.ComponentModel.DataAnnotations;

namespace TaymotiveModels.Models
{
    public class RegistrationRequest
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150, MinimumLength = 3,
            ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Range(18, 100,
            ErrorMessage = "La edad debe estar entre 18 y 100 años.")]
        public int Age { get; set; }

        [Range(20.0, 400.0,
            ErrorMessage = "Ingresa un peso válido en kilogramos.")]
        public double Weight { get; set; }

        [Range(0.80, 2.50,
            ErrorMessage = "Ingresa la altura en metros.")]
        public double Height { get; set; }

        [Required(ErrorMessage = "El objetivo es obligatorio.")]
        [StringLength(255,
            ErrorMessage = "El objetivo no puede superar los 255 caracteres.")]
        public string Goal { get; set; } = string.Empty;

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [StringLength(100, MinimumLength = 4,
            ErrorMessage = "El usuario debe tener entre 4 y 100 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9_.-]+$",
            ErrorMessage = "Utiliza letras, números, puntos o guiones.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma tu contraseña.")]
        [Compare(nameof(Password),
            ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
