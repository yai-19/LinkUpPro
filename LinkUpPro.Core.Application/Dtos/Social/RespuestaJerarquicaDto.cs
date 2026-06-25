

namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class RespuestaJerarquicaDto
    {
        public RespuestaDto Respuesta { get; set; } = null!;
        public string NombreAutor { get; set; } = null!;
        public string? FotoAutorUrl { get; set; }
        public List<RespuestaJerarquicaDto> SubRespuestas { get; set; } = new();
    }
}
