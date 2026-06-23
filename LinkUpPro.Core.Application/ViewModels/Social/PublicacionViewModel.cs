using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Application.ViewModels.Social
{
    public class PublicacionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El contenido de la publicación es obligatorio.")]
        [StringLength(1000, ErrorMessage = "El contenido no puede superar los 1000 caracteres.")]
        public string Contenido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un tipo de contenido.")]
        public TipoContenido TipoContenido { get; set; }

        [DataType(DataType.Upload)]
        public IFormFile? ImagenArchivo { get; set; }

        [Url(ErrorMessage = "Debe ingresar una URL válida si selecciona contenido de tipo Video.")]
        [StringLength(500, ErrorMessage = "El enlace no puede superar los 500 caracteres.")]
        public string? EnlaceYouTube { get; set; }

        [Required(ErrorMessage = "Debe definir la privacidad de la publicación.")]
        public Privacidad Privacidad { get; set; } = Privacidad.SoloAmigos;

        public bool PermiteComentarios { get; set; } = true;

        public string? RutaImagenActual { get; set; } 
    }
}