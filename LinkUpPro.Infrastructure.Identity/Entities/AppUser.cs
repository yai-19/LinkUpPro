using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Entities
{
    public class AppUser : IdentityUser
    {
        public required string Nombre { get; set; }
        public required string Apellidos { get; set; }
        public string? FotoPerfilURL { get; set; }

        // Para el requerimiento: "Las cuentas deben estar activas"
        public bool EstaActivo { get; set; } = false; 
    }
}
