using System;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class PartidaService : IPartidaService
    {
        private readonly ITurnoService _turnoService;

        public PartidaService(ITurnoService turnoService)
        {
            _turnoService = turnoService;
        }

        public void Rendirse(Partida partida, int numeroJugador)
        {
            if (partida.Estado == EstadoPartida.Finalizada)
            {
                throw new PosicionInvalidaException("La partida ya se encuentra finalizada.");
            }

            partida.Estado = EstadoPartida.Finalizada;
            partida.NumeroJugadorGanador = _turnoService.NumeroOponente(numeroJugador);
            partida.TerminoPorRendicion = true;
            partida.FechaFin = DateTime.UtcNow;
        }

        public double DuracionEnHoras(Partida partida)
        {
            var fin = partida.FechaFin ?? DateTime.UtcNow;
            return (fin - partida.FechaInicio).TotalHours;
        }

        public int IdDelOtroJugador(Partida partida, int numeroJugador) =>
            numeroJugador == 1 ? partida.Jugador2Id : partida.Jugador1Id;
    }
}