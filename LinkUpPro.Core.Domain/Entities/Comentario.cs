using LinkUpPro.Core.Domain.Common;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Comentario : BaseEntity
    {
        public required string Contenido { get; set; }         
        public bool EstaEditado { get; set; }
        public bool EstaEliminado { get; set; }       
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEdicion { get; set; }

        // fk
        public int PublicacionId { get; set; }
        public required Publicacion Publicacion { get; set; }

        // fk
        public required string UsuarioId { get; set; }
        //public Usuario Usuario { get; set; }

        // navigation property 
        public ICollection<Respuesta> Respuestas { get; set; } = new List<Respuesta>();
        public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
    }
}
