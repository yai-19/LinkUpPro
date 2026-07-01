using System;
using System.Collections.Generic;

namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class ListadoPartidasViewModel
    {
        public List<PartidaActivaItemViewModel> PartidasActivas { get; set; } = new();
        public HistorialPartidasViewModel Historial { get; set; } = new();
    }

    public class PartidaActivaItemViewModel
    {
        public int PartidaId { get; set; }
        public string NombreUsuarioAmigo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public double HorasJugando { get; set; }
        public string Estado { get; set; } = string.Empty;
        public bool TieneBarcosPendientes { get; set; }
    }
}
