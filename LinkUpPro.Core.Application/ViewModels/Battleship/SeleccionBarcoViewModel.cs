using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class SeleccionBarcoViewModel
    {
        public int PartidaId { get; set; }
        public List<BarcoPendienteItemViewModel> BarcosPendientes { get; set; } = new();

        [Required(ErrorMessage = "Debe seleccionar un barco.")]
        public int? BarcoSeleccionadoId { get; set; }
    }

    public class BarcoPendienteItemViewModel
    {
        public int BarcoId { get; set; }
        public string Tipo { get; set; } = null!;
        public int Tamano { get; set; }
    }
}
