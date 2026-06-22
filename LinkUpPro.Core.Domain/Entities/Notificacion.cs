using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common;


namespace LinkUpPro.Core.Domain.Entities
{
    public class Notificacion : BaseEntity
    {
        public TipoNotificacion TipoNotificacion { get; set; } 
        public required string Descripcion { get; set; }
        public bool EstaLeida { get; set; } = false;
        public DateTime FechaCreacion { get; set; }

        //fk
        public required string UsuarioOrigenId { get; set; }
        //public Usuario UsuarioOrigen { get; set; }

        public required string UsuarioDestinoId { get; set; }
        //public Usuario UsuarioDestino { get; set; }

       
        public int? PublicacionId { get; set; }
        public Publicacion? Publicacion { get; set; }

        public int? ComentarioId { get; set; }
        public Comentario? Comentario { get; set; }

        public int? RespuestaId { get; set; }
        public Respuesta? Respuesta { get; set; }
        public int? ReaccionId { get; set; }
        public Reaccion? Reaccion { get; set; }

    }
}
