using LinkUpPro.Core.Application.Dtos.Cuenta;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface ICuentaService
    {
        // Login / Logout
        Task<AutenticacionResponse> AutenticarAsync(LoginRequest peticion);
        Task CerrarSesionAsync();

        // Registro y activación
        Task<RegistroResponse> RegistrarAsync(RegistroRequest peticion, string origen);
        Task<ConfirmarCuentaResponse> ConfirmarCuentaAsync(string usuarioId, string token);
        Task<string> ReenviarConfirmacionAsync(ReenviarConfirmacionRequest peticion);

        // Recuperación de contraseña
        Task<string> OlvideContrasenaAsync(OlvideContrasenaRequest peticion);
        Task<RestablecerContrasenaResponse> RestablecerContrasenaAsync(RestablecerContrasenaRequest peticion);

        // Mi Perfil — Doc pág. 81
        Task<PerfilDto?> ObtenerPerfilAsync(string usuarioId);
        Task<ActualizarPerfilResponse> ActualizarPerfilAsync(ActualizarPerfilRequest peticion);
    }
}