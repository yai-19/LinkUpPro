using System;
using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Domain.Entities
{
    /// <summary>
    /// Estados posibles de una solicitud de amistad.
    /// Doc pág. 47
    /// </summary>

    /// <summary>
    /// Solicitud de amistad entre dos usuarios.
    /// Doc pág. 47
    /// </summary>
    public class SolicitudAmistad
    {
        public int Id { get; set; }
        public string EmisorId { get; set; } = null!; 
        public string ReceptorId { get; set; } = null!;

        public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.EnEspera;
        public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;
        public DateTime? FechaRespuesta { get; set; }
        public DateTime? FechaCancelacion { get; set; } 

        // ─── Visibilidad en historial del emisor (doc pág. 47)
        // Ocultar es lógico — no elimina ni cambia estado
        public bool VisibleParaEmisor { get; set; } = true;
    }

}
