using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;
using LinkUpPro.Core.Domain.Interfaces.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class PosicionamientoService : IPosicionamientoService
    {
        public const int TableroFilas = 12;
        public const int TableroColumnas = 12;

        private readonly IPartidaRepository _partidaRepository;
        private readonly IBarcoRepository _barcoRepository;
        private readonly ITurnoService _turnoService;
        private readonly IMapper _mapper;

        public PosicionamientoService(
            IPartidaRepository partidaRepository,
            IBarcoRepository barcoRepository,
            ITurnoService turnoService,
            IMapper mapper)
        {
            _partidaRepository = partidaRepository;
            _barcoRepository = barcoRepository;
            _turnoService = turnoService;
            _mapper = mapper;
        }

        public List<(int Fila, int Columna)> CalcularCeldas(Barco barco, int filaInicial, int columnaInicial, DireccionBarco direccion)
        {
            var celdas = new List<(int Fila, int Columna)>();

            for (int i = 0; i < barco.Tamano; i++)
            {
                int fila = filaInicial;
                int columna = columnaInicial;

                switch (direccion)
                {
                    case DireccionBarco.Arriba:
                        fila -= i;
                        break;
                    case DireccionBarco.Abajo:
                        fila += i;
                        break;
                    case DireccionBarco.Izquierda:
                        columna -= i;
                        break;
                    case DireccionBarco.Derecha:
                        columna += i;
                        break;
                }

                celdas.Add((fila, columna));
            }

            return celdas;
        }

        public void ValidarLimitesTablero(List<(int Fila, int Columna)> celdas)
        {
            foreach (var (fila, columna) in celdas)
            {
                if (fila < 0 || fila >= TableroFilas || columna < 0 || columna >= TableroColumnas)
                {
                    throw new PosicionInvalidaException();
                }
            }
        }

        public void ValidarSuperposicion(List<(int Fila, int Columna)> celdas, IEnumerable<PosicionBarco> posicionesExistentes)
        {
            var ocupadas = posicionesExistentes.Select(p => (p.Fila, p.Columna)).ToHashSet();

            foreach (var celda in celdas)
            {
                if (ocupadas.Contains(celda))
                {
                    throw new BarcoSuperpuestoException();
                }
            }
        }

        public async Task PosicionarBarcoAsync(int partidaId, int barcoId, int filaInicial, int columnaInicial, DireccionBarco direccion, string usuarioId)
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

            var barco = partida.Barcos.First(b => b.Id == barcoId);

            int numeroJugador = partida.Jugador1Id == usuarioId ? 1 : 2;
            if (barco.NumeroJugador != numeroJugador)
            {
                throw new AccesoDenegadoException();
            }

            var posicionesExistentes = partida.Barcos
                .Where(b => b.NumeroJugador == numeroJugador)
                .SelectMany(b => b.Posiciones);

            var celdas = CalcularCeldas(barco, filaInicial, columnaInicial, direccion);

            ValidarLimitesTablero(celdas);
            ValidarSuperposicion(celdas, posicionesExistentes);

            barco.Posiciones = celdas
                .Select(c => new PosicionBarco { Fila = c.Fila, Columna = c.Columna, BarcoId = barco.Id })
                .ToList();

            barco.Posicionado = true;

            await _barcoRepository.UpdateAsync(barco);

            var barcosDelJugador = partida.Barcos.Where(b => b.NumeroJugador == numeroJugador);
            if (JugadorTerminoPosicionamiento(barcosDelJugador))
            {
                if (JugadorTerminoPosicionamiento(partida.Barcos.Where(b => b.NumeroJugador == 1))
                    && JugadorTerminoPosicionamiento(partida.Barcos.Where(b => b.NumeroJugador == 2)))
                {
                    _turnoService.IniciarFaseDeAtaque(partida);
                    await _partidaRepository.UpdateAsync(partida);
                }
            }
        }

        public async Task<List<BarcoDto>> ObtenerNoPosicionadosAsync(int partidaId, int numeroJugador)
        {
            var barcos = await _barcoRepository.ObtenerNoPosicionadosAsync(partidaId, numeroJugador);
            return _mapper.Map<List<BarcoDto>>(barcos);
        }

        public async Task<BarcoDto> ObtenerBarcoPorIdAsync(int barcoId)
        {
            var barco = await _barcoRepository.GetByIdAsync(barcoId);
            return _mapper.Map<BarcoDto>(barco);
        }

        private bool JugadorTerminoPosicionamiento(IEnumerable<Barco> barcosDelJugador)
        {
            var lista = barcosDelJugador.ToList();
            return lista.Count == 5 && lista.All(b => b.Posicionado);
        }
    }
}