using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class SeleccionDireccionViewModel
    {
        public int PartidaId { get; set; }
        public int BarcoId { get; set; }

        [Range(0, 11, ErrorMessage = "La fila debe estar entre 0 y 11.")]
        public int FilaInicial { get; set; }

        [Range(0, 11, ErrorMessage = "La columna debe estar entre 0 y 11.")]
        public int ColumnaInicial { get; set; }

        [Required(ErrorMessage = "El tipo de barco es obligatorio.")]
        public string TipoBarco { get; set; } = null!;

        [Range(2, 5, ErrorMessage = "El tamaño del barco debe estar entre 2 y 5.")]
        public int TamanoBarco { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una dirección.")]
        public string? DireccionSeleccionada { get; set; }

        public string? MensajeError { get; set; }
    }
}
