using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Social
{
    public class RespuestaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La respuesta no puede estar vacía.")]
        [StringLength(500, ErrorMessage = "La respuesta no puede superar los 500 caracteres.")]
        public string Contenido { get; set; } = string.Empty;

        [Required]
        public int ComentarioId { get; set; }

        public int? RespuestaPadreId { get; set; } 
    }
}