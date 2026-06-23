
namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class ComentarioDto
    {
        public int Id { get; set; }
        public required string Contenido { get; set; } 
        public bool EstaEditado { get; set; }
        public bool EstaEliminado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEdicion { get; set; }
        public int PublicacionId { get; set; }
        public required string UsuarioId { get; set; } 
    }
}
