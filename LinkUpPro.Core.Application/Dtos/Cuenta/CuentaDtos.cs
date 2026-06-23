namespace LinkUpPro.Core.Application.Dtos.Cuenta
{
    // ─── LOGIN ───────────────────────────────────────────────────────────────────
    public class LoginRequest
    {
        public string? NombreUsuario { get; set; }
        public string? Contrasena { get; set; }
        public bool MantenerSesionIniciada { get; set; }
    }

    public class AutenticacionResponse
    {
        public bool TieneError { get; set; }
        public string? Error { get; set; }
        public bool EstaBloqueado { get; set; }
        public bool NoEstaActivo { get; set; }
    }

    // ─── REGISTRO ────────────────────────────────────────────────────────────────
    public class RegistroRequest
    {
        public string? Nombre { get; set; }
        public string? Apellidos { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? NombreUsuario { get; set; }
        public string? Contrasena { get; set; }
        public string? Telefono { get; set; }
        public string? FotoPerfilUrl { get; set; } // Ruta ya guardada por el controlador
    }

    public class RegistroResponse
    {
        public bool TieneError { get; set; }
        public List<string> Errores { get; set; } = new();
    }

    // ─── CONFIRMAR CUENTA ────────────────────────────────────────────────────────
    public class ConfirmarCuentaResponse
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }

    // ─── OLVIDE CONTRASEÑA ───────────────────────────────────────────────────────
    public class OlvideContrasenaRequest
    {
        public string? NombreUsuario { get; set; }
        public string? Origen { get; set; } // URL base del sitio para armar el enlace
    }

    // ─── RESTABLECER CONTRASEÑA ──────────────────────────────────────────────────
    public class RestablecerContrasenaRequest
    {
        public string? UsuarioId { get; set; }
        public string? Token { get; set; }
        public string? NuevaContrasena { get; set; }
    }

    public class RestablecerContrasenaResponse
    {
        public bool TieneError { get; set; }
        public List<string> Errores { get; set; } = new();
    }

    // ─── REENVIAR CONFIRMACIÓN ───────────────────────────────────────────────────
    public class ReenviarConfirmacionRequest
    {
        public string? NombreUsuario { get; set; }
        public string? Origen { get; set; }
    }

    // ─── PERFIL ──────────────────────────────────────────────────────────────────
    public class PerfilDto
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? NombreUsuario { get; set; }
        public string? FotoPerfilURL { get; set; }
    }

    public class ActualizarPerfilRequest
    {
        public string UsuarioId { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? NuevaFotoUrl { get; set; }      // null = conservar foto actual
        public string? FotoAnteriorUrl { get; set; }   // ruta local para eliminar si todo va bien
        // Contraseña (opcional — todos vacíos = no cambiar)
        public string? ContrasenaActual { get; set; }
        public string? NuevaContrasena { get; set; }
        public string? ConfirmacionNuevaContrasena { get; set; }
    }

    public class ActualizarPerfilResponse
    {
        public bool TieneError { get; set; }
        public List<string> Errores { get; set; } = new();
        public bool SeActualizoContrasena { get; set; } // true → hay que cerrar sesión
    }
}
