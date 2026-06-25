using System;
using System.Collections.Generic;
using LinkUpPro.Core.Application.Dtos.Cuenta;

namespace LinkUpPro.Core.Application.Dtos.Battleship
{
    public class PartidaDto
    {
        public int Id { get; set; }

        public UsuarioBasicoDto Jugador1 { get; set; } = null!;
        public UsuarioBasicoDto Jugador2 { get; set; } = null!;

        public string Estado { get; set; } = string.Empty;

        public int NumeroJugadorTurnoActual { get; set; }
        public DateTime FechaAsignacionTurno { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public int? NumeroJugadorGanador { get; set; }

        public bool TerminoPorRendicion { get; set; }
        public bool TerminoPorAbandono { get; set; }

        public double DuracionEnHoras { get; set; }

        public List<BarcoDto> Barcos { get; set; } = new();
        public List<AtaqueDto> Ataques { get; set; } = new();
    }
}