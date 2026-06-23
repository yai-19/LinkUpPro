using LinkUpPro.Core.Domain.Common;
using LinkUpPro.Core.Domain.Common.Enums.Social;


namespace LinkUpPro.Core.Domain.Entities.Social
{
    public class Notificacion : BaseEntity
    {
        public TipoNotificacion TipoNotificacion { get; set; } 
        public required string Descripcion { get; set; }
        public bool EstaLeida { get; set; } = false;
        public DateTime FechaCreacion { get; set; }

        public required string UsuarioOrigenId { get; set; }

        public required string UsuarioDestinoId { get; set; }

        public int? PublicacionId { get; set; }
        public Publicacion? Publicacion { get; set; }

        public int? ComentarioId { get; set; }
        public Comentario? Comentario { get; set; }

        public int? RespuestaId { get; set; }
        public Respuesta? Respuesta { get; set; }
       

    }
}
