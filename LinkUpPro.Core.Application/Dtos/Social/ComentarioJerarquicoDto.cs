

namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class ComentarioJerarquicoDto
    {
        public ComentarioDto Comentario { get; set; } = null!;
        public string NombreAutor { get; set; } = null!;
        public string? FotoAutorUrl { get; set; }
        public List<RespuestaJerarquicaDto> Respuestas { get; set; } = new();
    }
}
