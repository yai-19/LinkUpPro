using System.Collections.Generic;
using System.Linq;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class TableroService : ITableroService
    {
        private readonly ITurnoService _turnoService;

        public TableroService(ITurnoService turnoService)
        {
            _turnoService = turnoService;
        }

        public TableroDto ConstruirTableroPosicionamiento(Partida partida, int numeroJugador)
        {
            var celdas = new List<CeldaTableroDto>();

            var posicionesOcupadas = partida.Barcos
                .Where(b => b.NumeroJugador == numeroJugador)
                .SelectMany(b => b.Posiciones)
                .ToList();

            for (int fila = 0; fila < TableroDto.Filas; fila++)
            {
                for (int columna = 0; columna < TableroDto.Columnas; columna++)
                {
                    var posicion = posicionesOcupadas.FirstOrDefault(p => p.Fila == fila && p.Columna == columna);

                    celdas.Add(new CeldaTableroDto
                    {
                        Fila = fila,
                        Columna = columna,
                        TieneBarco = posicion != null,
                        FueAtacada = posicion?.Impactada ?? false,
                        AtaqueAcertado = posicion?.Impactada ?? false
                    });
                }
            }

            return new TableroDto
            {
                PartidaId = partida.Id,
                Celdas = celdas,
                PermiteInteraccion = false
            };
        }

        public TableroDto ConstruirTableroAtaque(Partida partida, int numeroJugador)
        {
            var celdas = new List<CeldaTableroDto>();

            var ataquesDelJugador = partida.Ataques
                .Where(a => a.NumeroJugadorAtacante == numeroJugador)
                .ToList();

            for (int fila = 0; fila < TableroDto.Filas; fila++)
            {
                for (int columna = 0; columna < TableroDto.Columnas; columna++)
                {
                    var ataque = ataquesDelJugador.FirstOrDefault(a => a.Fila == fila && a.Columna == columna);

                    celdas.Add(new CeldaTableroDto
                    {
                        Fila = fila,
                        Columna = columna,
                        TieneBarco = false,
                        FueAtacada = ataque != null,
                        AtaqueAcertado = ataque?.Resultado == ResultadoAtaque.Acertado
                    });
                }
            }

            bool esElTurnoDelJugador = partida.Estado == EstadoPartida.EnCurso
                                       && partida.NumeroJugadorTurnoActual == numeroJugador;

            string? mensaje = partida.Estado switch
            {
                EstadoPartida.Finalizada => null,
                _ when esElTurnoDelJugador => null,
                _ => $"Es turno del jugador {partida.NumeroJugadorTurnoActual} de atacar"
            };

            return new TableroDto
            {
                PartidaId = partida.Id,
                Celdas = celdas,
                MensajeEstado = mensaje,
                PermiteInteraccion = esElTurnoDelJugador
            };
        }
    }
}