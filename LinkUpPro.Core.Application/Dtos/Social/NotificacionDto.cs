using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class NotificacionDto
    {
        public int Id { get; set; }
        public TipoNotificacion TipoNotificacion { get; set; }
        public required string Descripcion { get; set; } 
        public bool EstaLeida { get; set; }
        public DateTime FechaCreacion { get; set; }
        public required string UsuarioOrigenId { get; set; } 
        public required string UsuarioDestinoId { get; set; } 
        public int? PublicacionId { get; set; }
        public int? ComentarioId { get; set; }
        public int? RespuestaId { get; set; }
    }
}
