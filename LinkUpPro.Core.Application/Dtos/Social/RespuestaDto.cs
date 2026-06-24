
namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class RespuestaDto
    {
        public int Id { get; set; }
        public required string Contenido { get; set; } 
        public bool EstaEditada { get; set; }
        public bool EstaEliminada { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEdicion { get; set; }
        public int ComentarioId { get; set; }
        public int? RespuestaPadreId { get; set; }
        public required string UsuarioId { get; set; } 
    }
}