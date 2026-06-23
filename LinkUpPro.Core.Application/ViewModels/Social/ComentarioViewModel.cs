using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Social
{
    public class ComentarioViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El contenido del comentario no puede estar vacío.")]
        [StringLength(500, ErrorMessage = "El comentario no puede superar los 500 caracteres.")]
        public string Contenido { get; set; } = string.Empty;

        [Required]
        public int PublicacionId { get; set; }
    }
}