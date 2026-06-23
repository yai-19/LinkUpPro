using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Application.Dtos.SolicitudAmistad
{
    public class SolicitudEnviadaDto
    {
        public int Id { get; set; }
        public string ReceptorId { get; set; } = null!;
        public string ReceptorNombre { get; set; } = null!;
        public string ReceptorApellidos { get; set; } = null!;
        public string? ReceptorUsername { get; set; }
        public string? ReceptorFoto { get; set; }
        public int AmigosEnComun { get; set; }
        public DateTime FechaEnvio { get; set; }
        public EstadoSolicitud Estado { get; set; }
        public DateTime? FechaRespuesta { get; set; }
    }
}