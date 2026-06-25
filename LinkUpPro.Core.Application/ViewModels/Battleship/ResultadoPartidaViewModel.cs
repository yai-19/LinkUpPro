using System;

namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class ResultadoPartidaViewModel
    {
        public int PartidaId { get; set; }
        public bool Gano { get; set; }
        public string NombreGanador { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public double DuracionEnHoras { get; set; }
        public bool TerminoPorRendicion { get; set; }
        public bool TerminoPorAbandono { get; set; }
        public TableroViewModel TableroAtaquePropio { get; set; } = null!;
    }
}
