using System;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class TurnoService : ITurnoService
    {
        public static readonly TimeSpan TiempoLimiteAbandono = TimeSpan.FromHours(48);

        public int NumeroOponente(int numeroJugador) =>
            numeroJugador == 1 ? 2 : 1;

        public void ValidarTurno(Partida partida, int numeroJugador)
        {
            if (partida.Estado != EstadoPartida.EnCurso)
            {
                throw new TurnoInvalidoException();
            }

            if (partida.NumeroJugadorTurnoActual != numeroJugador)
            {
                throw new TurnoInvalidoException();
            }
        }

        public void IniciarFaseDeAtaque(Partida partida)
        {
            partida.Estado = EstadoPartida.EnCurso;
            partida.NumeroJugadorTurnoActual = 1;
            partida.FechaAsignacionTurno = DateTime.UtcNow;
        }

        public void CambiarTurno(Partida partida)
        {
            partida.NumeroJugadorTurnoActual = NumeroOponente(partida.NumeroJugadorTurnoActual);
            partida.FechaAsignacionTurno = DateTime.UtcNow;
        }

        public bool DebeFinalizarPorAbandono(Partida partida, DateTime ahoraUtc)
        {
            return partida.Estado == EstadoPartida.EnCurso
                   && (ahoraUtc - partida.FechaAsignacionTurno) >= TiempoLimiteAbandono;
        }

        public void FinalizarPorAbandono(Partida partida, DateTime ahoraUtc)
        {
            if (!DebeFinalizarPorAbandono(partida, ahoraUtc))
            {
                return;
            }

            partida.Estado = EstadoPartida.Finalizada;
            partida.NumeroJugadorGanador = NumeroOponente(partida.NumeroJugadorTurnoActual);
            partida.TerminoPorAbandono = true;
            partida.FechaFin = ahoraUtc;
        }
    }
}