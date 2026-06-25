using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;
using LinkUpPro.Core.Domain.Interfaces.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class PartidaService : IPartidaService
    {
        private readonly IPartidaRepository _partidaRepository;
        private readonly IBarcoRepository _barcoRepository;
        private readonly ITurnoService _turnoService;
        private readonly IUsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public PartidaService(
            IPartidaRepository partidaRepository,
            IBarcoRepository barcoRepository,
            ITurnoService turnoService,
            IUsuarioService usuarioService,
            IMapper mapper)
        {
            _partidaRepository = partidaRepository;
            _barcoRepository = barcoRepository;
            _turnoService = turnoService;
            _usuarioService = usuarioService;
            _mapper = mapper;
        }

        public async Task<PartidaDto?> ObtenerPorIdAsync(int id, string usuarioId)
        {
            var partida = await _partidaRepository.ObtenerPorIdConBarcosYAtaquesAsync(id);
            if (partida == null) return null;

            if (partida.Jugador1Id != usuarioId && partida.Jugador2Id != usuarioId)
            {
                throw new AccesoDenegadoException();
            }

            var dto = _mapper.Map<PartidaDto>(partida);
            await PopulatePlayersAsync(partida, dto);
            return dto;
        }

        public async Task<List<PartidaDto>> ObtenerActivasPorUsuarioAsync(string usuarioId)
        {
            var partidas = await _partidaRepository.ObtenerActivasPorUsuarioAsync(usuarioId);
            var dtos = new List<PartidaDto>();
            foreach (var p in partidas)
            {
                var dto = _mapper.Map<PartidaDto>(p);
                await PopulatePlayersAsync(p, dto);
                dtos.Add(dto);
            }
            return dtos;
        }

        public async Task<List<PartidaDto>> ObtenerHistorialPorUsuarioAsync(string usuarioId)
        {
            var partidas = await _partidaRepository.ObtenerHistorialPorUsuarioAsync(usuarioId);
            var dtos = new List<PartidaDto>();
            foreach (var p in partidas)
            {
                var dto = _mapper.Map<PartidaDto>(p);
                await PopulatePlayersAsync(p, dto);
                dtos.Add(dto);
            }
            return dtos;
        }

        public async Task<bool> ExistePartidaActivaEntreUsuariosAsync(string usuario1Id, string usuario2Id)
        {
            return await _partidaRepository.ExistePartidaActivaEntreUsuariosAsync(usuario1Id, usuario2Id);
        }

        public async Task<PartidaDto> IniciarPartidaAsync(string usuarioId, string amigoId)
        {
            var existeActiva = await _partidaRepository.ExistePartidaActivaEntreUsuariosAsync(usuarioId, amigoId);
            if (existeActiva)
            {
                throw new PosicionInvalidaException("Ya existe una partida activa con este usuario.");
            }

            var partida = new Partida
            {
                Jugador1Id = usuarioId,
                Jugador2Id = amigoId,
                Estado = EstadoPartida.EnPosicionamiento,
                FechaInicio = DateTime.UtcNow
            };

            await _partidaRepository.AddAsync(partida);

            var tipos = new[] { TipoBarco.Destructor, TipoBarco.Submarino, TipoBarco.Submarino, TipoBarco.Crucero, TipoBarco.Acorazado };

            foreach (var numeroJugador in new[] { 1, 2 })
            {
                foreach (var tipo in tipos)
                {
                    await _barcoRepository.AddAsync(new Barco
                    {
                        PartidaId = partida.Id,
                        NumeroJugador = numeroJugador,
                        Tipo = tipo,
                        Posicionado = false
                    });
                }
            }

            var partidaCompleta = await _partidaRepository.ObtenerPorIdConBarcosYAtaquesAsync(partida.Id);
            var dto = _mapper.Map<PartidaDto>(partidaCompleta!);
            await PopulatePlayersAsync(partidaCompleta!, dto);
            return dto;
        }

        public async Task RendirseAsync(int partidaId, string usuarioId)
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

            if (partida.Estado == EstadoPartida.Finalizada)
            {
                throw new PosicionInvalidaException("La partida ya se encuentra finalizada.");
            }

            int numeroJugador = partida.Jugador1Id == usuarioId ? 1 : 2;

            partida.Estado = EstadoPartida.Finalizada;
            partida.NumeroJugadorGanador = _turnoService.NumeroOponente(numeroJugador);
            partida.TerminoPorRendicion = true;
            partida.FechaFin = DateTime.UtcNow;

            await _partidaRepository.UpdateAsync(partida);
        }

        public double DuracionEnHoras(PartidaDto partida)
        {
            var fin = partida.FechaFin ?? DateTime.UtcNow;
            return (fin - partida.FechaInicio).TotalHours;
        }

        public async Task ValidarYProcesarAbandonoAsync(int partidaId)
        {
            var partida = await _partidaRepository.ObtenerPorIdConBarcosYAtaquesAsync(partidaId);
            if (partida != null && _turnoService.DebeFinalizarPorAbandono(partida, DateTime.UtcNow))
            {
                _turnoService.FinalizarPorAbandono(partida, DateTime.UtcNow);
                await _partidaRepository.UpdateAsync(partida);
            }
        }

        private async Task PopulatePlayersAsync(Partida entity, PartidaDto dto)
        {
            var j1 = await _usuarioService.ObtenerUsuarioPorIdAsync(entity.Jugador1Id);
            if (j1 != null) dto.Jugador1 = j1;

            var j2 = await _usuarioService.ObtenerUsuarioPorIdAsync(entity.Jugador2Id);
            if (j2 != null) dto.Jugador2 = j2;

            dto.DuracionEnHoras = DuracionEnHoras(dto);

            dto.Barcos = entity.Barcos.Select(b => new BarcoDto
            {
                Id = b.Id,
                PartidaId = b.PartidaId,
                NumeroJugador = b.NumeroJugador,
                Tipo = b.Tipo.ToString(),
                Tamano = b.Tamano,
                Posicionado = b.Posicionado
            }).ToList();

            dto.Ataques = entity.Ataques.Select(a => new AtaqueDto
            {
                Id = a.Id,
                PartidaId = a.PartidaId,
                NumeroJugadorAtacante = a.NumeroJugadorAtacante,
                Fila = a.Fila,
                Columna = a.Columna,
                Resultado = a.Resultado.ToString(),
                FechaHora = a.FechaHora
            }).ToList();

            dto.NumeroJugadorTurnoActual = entity.NumeroJugadorTurnoActual;
            dto.FechaAsignacionTurno = entity.FechaAsignacionTurno;
        }
    }
}