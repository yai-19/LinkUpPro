using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common;
using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Domain.Entities.Social
{
    public class Publicacion : BaseEntity
    {
        public required string Contenido { get; set; }        
        public TipoContenido TipoContenido { get; set; } 
        public string? RutaImagen { get; set; }       
        public string? EnlaceYouTube { get; set; }    
        public string? IdVideoYouTube { get; set; }  
        public Privacidad Privacidad { get; set; } = Privacidad.SoloAmigos;
        public bool PermiteComentarios { get; set; } = true;
        public bool EstaEditada { get; set; }
        public bool EstaEliminada { get; set; }       
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEdicion { get; set; }

        public required string UsuarioId { get; set; }         
        

        // Navegación
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
        public ICollection<Reaccion> Reacciones { get; set; } = new List<Reaccion>();
        public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
    }
}
