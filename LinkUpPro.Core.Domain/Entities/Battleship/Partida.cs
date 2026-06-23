using System;
using System.Collections.Generic;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;

namespace LinkUpPro.Core.Domain.Entities.Battleship
{
    public class Partida
    {
        public int Id { get; set; }

        public int Jugador1Id { get; set; }
        public int Jugador2Id { get; set; }

        public EstadoPartida Estado { get; set; } = EstadoPartida.EnPosicionamiento;

        public int NumeroJugadorTurnoActual { get; set; }
        public DateTime FechaAsignacionTurno { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public int? NumeroJugadorGanador { get; set; }

        public bool TerminoPorRendicion { get; set; } = false;
        public bool TerminoPorAbandono { get; set; } = false;

        public ICollection<Barco> Barcos { get; set; } = new List<Barco>();
        public ICollection<Ataque> Ataques { get; set; } = new List<Ataque>();
    }
}