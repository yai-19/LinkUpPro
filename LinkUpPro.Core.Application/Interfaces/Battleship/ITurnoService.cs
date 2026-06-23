using System;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface ITurnoService
    {
        int NumeroOponente(int numeroJugador);

        void ValidarTurno(Partida partida, int numeroJugador);

        void IniciarFaseDeAtaque(Partida partida);

        void CambiarTurno(Partida partida);

        bool DebeFinalizarPorAbandono(Partida partida, DateTime ahoraUtc);

        void FinalizarPorAbandono(Partida partida, DateTime ahoraUtc);
    }
}