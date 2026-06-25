using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class SeleccionAmigoViewModel
    {
        public List<AmigoDisponibleViewModel> AmigosDisponibles { get; set; } = new();
        public string? Buscar { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un amigo.")]
        public string? AmigoSeleccionadoId { get; set; }
    }

    public class AmigoDisponibleViewModel
    {
        public string Id { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Foto { get; set; } = null!;
    }
}
