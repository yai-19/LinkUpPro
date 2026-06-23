using System;
using System.Linq;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class AtaqueService : IAtaqueService
    {
        private readonly ITurnoService _turnoService;

        public AtaqueService(ITurnoService turnoService)
        {
            _turnoService = turnoService;
        }

        public void ValidarCeldaNoAtacada(Partida partida, int numeroJugador, int fila, int columna)
        {
            bool yaAtacada = partida.Ataques.Any(a =>
                a.NumeroJugadorAtacante == numeroJugador &&
                a.Fila == fila &&
                a.Columna == columna);

            if (yaAtacada)
            {
                throw new CeldaYaAtacadaException();
            }
        }


        public bool BarcoHundido(Barco barco)

        {
            return barco.Posicionado
                   && barco.Posiciones.Count == barco.Tamano
                   && barco.Posiciones.All(p => p.Impactada);
        }

        public bool TodosLosBarcosHundidos(Partida partida, int numeroJugador)
        {
            var barcosDelJugador = partida.Barcos.Where(b => b.NumeroJugador == numeroJugador).ToList();
            return barcosDelJugador.Count == 5 && barcosDelJugador.All(BarcoHundido);
        }

        public Ataque RegistrarAtaque(Partida partida, int numeroJugador, int fila, int columna)
        {
            _turnoService.ValidarTurno(partida, numeroJugador);
            ValidarCeldaNoAtacada(partida, numeroJugador, fila, columna);

            int numeroOponente = _turnoService.NumeroOponente(numeroJugador);

            var posicionImpactada = partida.Barcos
                .Where(b => b.NumeroJugador == numeroOponente)
                .SelectMany(b => b.Posiciones)
                .FirstOrDefault(p => p.Fila == fila && p.Columna == columna);

            var resultado = posicionImpactada != null ? ResultadoAtaque.Acertado : ResultadoAtaque.Fallado;

            if (posicionImpactada != null)
            {
                posicionImpactada.Impactada = true;
            }

            var ataque = new Ataque
            {
                PartidaId = partida.Id,
                NumeroJugadorAtacante = numeroJugador,
                Fila = fila,
                Columna = columna,
                Resultado = resultado,
                FechaHora = DateTime.UtcNow
            };

            partida.Ataques.Add(ataque);

            if (TodosLosBarcosHundidos(partida, numeroOponente))
            {
                partida.Estado = EstadoPartida.Finalizada;
                partida.NumeroJugadorGanador = numeroJugador;
                partida.FechaFin = DateTime.UtcNow;
            }
            else
            {
                _turnoService.CambiarTurno(partida);
            }

            return ataque;
        }
    }
}