using System;

namespace LinkUpPro.Core.Application.Dtos.Battleship
{
    public class PartidaDto
    {
        public int Id { get; set; }

        public int Jugador1Id { get; set; }
        public int Jugador2Id { get; set; }

        public string Estado { get; set; } = string.Empty;

        public int NumeroJugadorTurnoActual { get; set; }
        public DateTime FechaAsignacionTurno { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public int? NumeroJugadorGanador { get; set; }

        public bool TerminoPorRendicion { get; set; }
        public bool TerminoPorAbandono { get; set; }

        public double DuracionEnHoras { get; set; }
    }
}