namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class AmigoResumenDto
    {
        public string UsuarioId { get; set; } = null!;
        public string NombreCompleto { get; set; } = null!;
        public string NombreUsuario { get; set; } = null!;
        public string? FotoPerfilUrl { get; set; }
        public int AmistadId { get; set; }
        public DateTime FechaAmistad { get; set; }
    }
}