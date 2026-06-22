using LinkUpPro.Core.Domain.Common;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Respuesta : BaseEntity
    {
        public required string Contenido { get; set; }         
        public bool EstaEditada { get; set; }
        public bool EstaEliminada { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEdicion { get; set; }

        // fk
        public int ComentarioId { get; set; }
        public required Comentario Comentario { get; set; }

        // fk
        public int? RespuestaPadreId { get; set; }
        public Respuesta? RespuestaPadre { get; set; }

        // fk
        public required string UsuarioId { get; set; }
        //public Usuario Usuario { get; set; }

        // navigation property
        public ICollection<Respuesta> Respuestas { get; set; } = new List<Respuesta>();
        public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
    }
}
