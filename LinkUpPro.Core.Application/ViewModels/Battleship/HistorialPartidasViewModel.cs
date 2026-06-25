using System;
using System.Collections.Generic;

namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class HistorialPartidasViewModel
    {
        public List<PartidaHistorialItemViewModel> Partidas { get; set; } = new();
        public int TotalJugadas { get; set; }
        public int TotalGanadas { get; set; }
        public int TotalPerdidas { get; set; }
    }

    public class PartidaHistorialItemViewModel
    {
        public int PartidaId { get; set; }
        public string NombreUsuarioAmigo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public double DuracionEnHoras { get; set; }
        public bool Gano { get; set; }
        public string NombreGanador { get; set; } = string.Empty;
    }
}
