namespace LinkUpPro.Core.Application.Dtos.SolicitudAmistad
{
    public class AmigoEnComunDto
    {
        public string Id { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string? Username { get; set; }
        public string? Foto { get; set; }
    }
}