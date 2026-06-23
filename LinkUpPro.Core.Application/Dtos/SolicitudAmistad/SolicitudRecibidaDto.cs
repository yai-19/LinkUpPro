namespace LinkUpPro.Core.Application.Dtos.SolicitudAmistad
{
    
    public class SolicitudRecibidaDto
    {
        public int Id { get; set; }
        public string EmisorId { get; set; } = null!;
        public string EmisorNombre { get; set; } = null!;
        public string EmisorApellidos { get; set; } = null!;
        public string? EmisorUsername { get; set; }
        public string? EmisorFoto { get; set; }
        public int AmigosEnComun { get; set; }
        public DateTime FechaEnvio { get; set; }
    }
}