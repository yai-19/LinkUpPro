namespace LinkUpPro.Core.Application.Dtos.Cuenta
{
    public class UsuarioBasicoDto
    {
        public string Id { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Foto { get; set; } = null!;
        public bool EstaActivo { get; set; }
    }
}
