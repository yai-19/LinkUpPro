using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;
using LinkUpPro.Core.Domain.Interfaces.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class TableroService : ITableroService
    {
        private readonly IPartidaRepository _partidaRepository;
        private readonly ITurnoService _turnoService;

        public TableroService(IPartidaRepository partidaRepository, ITurnoService turnoService)
        {
            _partidaRepository = partidaRepository;
            _turnoService = turnoService;
        }

        public async Task<TableroDto> ConstruirTableroPosicionamientoAsync(int partidaId, string usuarioId)
        {
            var partida = await _partidaRepository.ObtenerPorIdConBarcosYAtaquesAsync(partidaId);
            if (partida == null)
            {
                throw new PartidaNoEncontradaException();
            }

            if (partida.Jugador1Id != usuarioId && partida.Jugador2Id != usuarioId)
            {
                throw new AccesoDenegadoException();
            }

            int numeroJugador = partida.Jugador1Id == usuarioId ? 1 : 2;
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

        public async Task<TableroDto> ConstruirTableroAtaqueAsync(int partidaId, string usuarioId)
        {
            var partida = await _partidaRepository.ObtenerPorIdConBarcosYAtaquesAsync(partidaId);
            if (partida == null)
            {
                throw new PartidaNoEncontradaException();
            }

            if (partida.Jugador1Id != usuarioId && partida.Jugador2Id != usuarioId)
            {
                throw new AccesoDenegadoException();
            }

            int numeroJugador = partida.Jugador1Id == usuarioId ? 1 : 2;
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
                EstadoPartida.EnPosicionamiento => "Fase de posicionamiento: esperando a que el oponente coloque sus barcos",
                _ when esElTurnoDelJugador => null,
                _ => "Es el turno de tu oponente de atacar"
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