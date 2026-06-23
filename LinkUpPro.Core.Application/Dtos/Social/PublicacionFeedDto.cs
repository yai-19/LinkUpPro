

namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class PublicacionFeedDto
    {
        public int Id { get; set; }
        public string Contenido { get; set; } = null!;
        public string? RutaImagen { get; set; }
        public string? EnlaceYouTube { get; set; }
        public string? IdVideoYouTube { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioId { get; set; } = null!;
        public string NombreAutor { get; set; } = null!;
        public string? FotoAutorUrl { get; set; }

        // Contadores e hilos
        public List<ComentarioJerarquicoDto> ComentariosRaiz { get; set; } = new();
        public PublicacionDto Publicacion { get; set; } = null!;
        public int TotalMeGusta { get; set; }
        public int TotalNoMeGusta { get; set; }

    }
}
