using System.Collections.Generic;

namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class TableroViewModel
    {
        public int PartidaId { get; set; }
        public List<CeldaViewModel> Celdas { get; set; } = new();
        public string? MensajeEstado { get; set; }
        public bool PermiteInteraccion { get; set; }
    }
}
