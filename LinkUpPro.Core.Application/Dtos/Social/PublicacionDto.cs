using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class PublicacionDto
    {
        public int Id { get; set; }
        public required string Contenido { get; set; }
        public TipoContenido TipoContenido { get; set; }
        public string? RutaImagen { get; set; }
        public string? EnlaceYouTube { get; set; }
        public string? IdVideoYouTube { get; set; }
        public Privacidad Privacidad { get; set; }
        public bool PermiteComentarios { get; set; }
        public bool EstaEditada { get; set; }
        public bool EstaEliminada { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEdicion { get; set; }
        public required string UsuarioId { get; set; } 
    }
}
