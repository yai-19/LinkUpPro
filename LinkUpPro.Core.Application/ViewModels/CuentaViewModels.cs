using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Cuenta
{

    public class LoginViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        [Display(Name = "Nombre de usuario")]
        public string? NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string? Contrasena { get; set; }

        [Display(Name = "Mantener sesión iniciada")]
        public bool MantenerSesionIniciada { get; set; }
    }


    public class RegistroViewModel
    {
        [Required(ErrorMessage = "El nombre es requerido.")]
        [Display(Name = "Nombre")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es requerido.")]
        [Display(Name = "Apellido")]
        public string? Apellidos { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido.")]
        [RegularExpression(@"^(809|829|849)-\d{3}-\d{4}$",
            ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana (ej. 809-555-1234).")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "El correo electrónico es requerido.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
        [Display(Name = "Correo electrónico")]
        public string? CorreoElectronico { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        [Display(Name = "Nombre de usuario")]
        public string? NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [Display(Name = "Contraseña")]
        public string? Contrasena { get; set; }

        [Required(ErrorMessage = "La confirmación de contraseña es requerida.")]
        [DataType(DataType.Password)]
        [Compare("Contrasena", ErrorMessage = "La contraseña y su confirmación no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string? ConfirmarContrasena { get; set; }

        public string? FotoPerfilPath { get; set; }
    }


    public class OlvideContrasenaViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        [Display(Name = "Nombre de usuario")]
        public string? NombreUsuario { get; set; }
    }


    public class RestablecerContrasenaViewModel
    {

        public string? UsuarioId { get; set; }
        public string? Token { get; set; }

        [Required(ErrorMessage = "La nueva contraseña es requerida.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [Display(Name = "Nueva contraseña")]
        public string? NuevaContrasena { get; set; }

        [Required(ErrorMessage = "La confirmación es requerida.")]
        [DataType(DataType.Password)]
        [Compare("NuevaContrasena", ErrorMessage = "La nueva contraseña y su confirmación no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string? ConfirmarContrasena { get; set; }
    }


    public class ReenviarConfirmacionViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        [Display(Name = "Nombre de usuario")]
        public string? NombreUsuario { get; set; }
    }


    public class PerfilViewModel
    {

        public string Id { get; set; } = string.Empty;
        public string? CorreoElectronico { get; set; }
        public string? NombreUsuario { get; set; }
        public string? FotoPerfilURL { get; set; }


        [Required(ErrorMessage = "Debe ingresar su nombre.")]
        [Display(Name = "Nombre")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "Debe ingresar su apellido.")]
        [Display(Name = "Apellido")]
        public string? Apellidos { get; set; }

        [Required(ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        [RegularExpression(@"^(809|829|849)-\d{3}-\d{4}$",
            ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }


        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string? ContrasenaActual { get; set; }

        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "La nueva contraseña debe tener al menos 8 caracteres.")]
        [Display(Name = "Nueva contraseña")]
        public string? NuevaContrasena { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar nueva contraseña")]
        public string? ConfirmarNuevaContrasena { get; set; }
    }


    public class AuthViewModel
    {
        public LoginViewModel LoginModel { get; set; } = new LoginViewModel();
        public RegistroViewModel RegistroModel { get; set; } = new RegistroViewModel();
        public string ActivePanel { get; set; } = "login";
    }
}

