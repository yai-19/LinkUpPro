using System.Security.Claims;
using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.App.Controllers
{
    [Authorize]
    public class BattleshipController : Controller
    {
        private readonly IPosicionamientoService _posicionamientoService;
        private readonly ITurnoService _turnoService;
        private readonly IAtaqueService _ataqueService;
        private readonly IPartidaService _partidaService;
        private readonly ITableroService _tableroService;
        private readonly IAmistadService _amistadService;
        private readonly IUsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public BattleshipController(
            IPosicionamientoService posicionamientoService,
            ITurnoService turnoService,
            IAtaqueService ataqueService,
            IPartidaService partidaService,
            ITableroService tableroService,
            IAmistadService amistadService,
            IUsuarioService usuarioService,
            IMapper mapper)
        {
            _posicionamientoService = posicionamientoService;
            _turnoService = turnoService;
            _ataqueService = ataqueService;
            _partidaService = partidaService;
            _tableroService = tableroService;
            _amistadService = amistadService;
            _usuarioService = usuarioService;
            _mapper = mapper;
        }

        private string UsuarioActualId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        }

        private TableroViewModel MapearTablero(TableroDto dto)
        {
            return new TableroViewModel
            {
                PartidaId = dto.PartidaId,
                MensajeEstado = dto.MensajeEstado,
                PermiteInteraccion = dto.PermiteInteraccion,
                Celdas = dto.Celdas.Select(c => new CeldaViewModel
                {
                    Fila = c.Fila,
                    Columna = c.Columna,
                    TieneBarco = c.TieneBarco,
                    FueAtacada = c.FueAtacada,
                    AtaqueAcertado = c.AtaqueAcertado
                }).ToList()
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarioId = UsuarioActualId();

            var activas = await _partidaService.ObtenerActivasPorUsuarioAsync(usuarioId);
            var finalizadas = await _partidaService.ObtenerHistorialPorUsuarioAsync(usuarioId);

            var vm = new ListadoPartidasViewModel
            {
                PartidasActivas = activas.Select(p => {
                    int numeroJugador = p.Jugador1.Id == usuarioId ? 1 : 2;
                    bool tieneBarcosPendientes = p.Barcos.Any(b => b.NumeroJugador == numeroJugador && !b.Posicionado);
                    return new PartidaActivaItemViewModel
                    {
                        PartidaId = p.Id,
                        NombreUsuarioAmigo = p.Jugador1.Id == usuarioId ? p.Jugador2.Username : p.Jugador1.Username,
                        FechaInicio = p.FechaInicio,
                        HorasJugando = _partidaService.DuracionEnHoras(p),
                        Estado = p.Estado,
                        TieneBarcosPendientes = tieneBarcosPendientes
                    };
                }).ToList(),

                Historial = new HistorialPartidasViewModel
                {
                    Partidas = finalizadas.Select(p => new PartidaHistorialItemViewModel
                    {
                        PartidaId = p.Id,
                        NombreUsuarioAmigo = p.Jugador1.Id == usuarioId ? p.Jugador2.Username : p.Jugador1.Username,
                        FechaInicio = p.FechaInicio,
                        FechaFin = p.FechaFin,
                        DuracionEnHoras = _partidaService.DuracionEnHoras(p),
                        Gano = p.NumeroJugadorGanador == (p.Jugador1.Id == usuarioId ? 1 : 2),
                        NombreGanador = p.NumeroJugadorGanador == (p.Jugador1.Id == usuarioId ? 1 : 2) ? "Yo" : (p.Jugador1.Id == usuarioId ? p.Jugador2.Username : p.Jugador1.Username)
                    }).ToList(),
                    TotalJugadas = finalizadas.Count,
                    TotalGanadas = finalizadas.Count(p => p.NumeroJugadorGanador == (p.Jugador1.Id == usuarioId ? 1 : 2)),
                    TotalPerdidas = finalizadas.Count(p => p.NumeroJugadorGanador != (p.Jugador1.Id == usuarioId ? 1 : 2))
                }
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> SeleccionarAmigo(string? buscar)
        {
            var usuarioId = UsuarioActualId();
            var amigosIds = await _amistadService.ObtenerIdsAmigosActivosAsync(usuarioId);
            var partidasActivas = await _partidaService.ObtenerActivasPorUsuarioAsync(usuarioId);
            var amigosConPartidaActiva = partidasActivas
                .Select(p => p.Jugador1.Id == usuarioId ? p.Jugador2.Id : p.Jugador1.Id)
                .ToHashSet();

            var amigosDisponiblesIds = amigosIds.Where(id => !amigosConPartidaActiva.Contains(id)).ToList();
            var amigosDisponibles = new List<AmigoDisponibleViewModel>();

            foreach (var amigoId in amigosDisponiblesIds)
            {
                var usuarioDto = await _usuarioService.ObtenerUsuarioPorIdAsync(amigoId);
                if (usuarioDto != null && usuarioDto.EstaActivo)
                {
                    if (!string.IsNullOrEmpty(buscar) && !usuarioDto.Username.Contains(buscar, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    amigosDisponibles.Add(new AmigoDisponibleViewModel
                    {
                        Id = usuarioDto.Id,
                        Nombre = usuarioDto.Nombre,
                        Apellidos = usuarioDto.Apellidos,
                        Username = usuarioDto.Username,
                        Foto = usuarioDto.Foto
                    });
                }
            }

            var vm = new SeleccionAmigoViewModel
            {
                AmigosDisponibles = amigosDisponibles,
                Buscar = buscar
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IniciarPartida(SeleccionAmigoViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View("SeleccionarAmigo", modelo);
            }

            var usuarioId = UsuarioActualId();

            try
            {
                var partida = await _partidaService.IniciarPartidaAsync(usuarioId, modelo.AmigoSeleccionadoId!);
                return RedirectToAction(nameof(SeleccionarBarco), new { partidaId = partida.Id });
            }
            catch (BattleshipDomainException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("SeleccionarAmigo", modelo);
            }
        }

        [HttpGet]
        public async Task<IActionResult> SeleccionarBarco(int partidaId)
        {
            var usuarioId = UsuarioActualId();
            try
            {
                var partida = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);

                if (partida == null)
                {
                    return NotFound();
                }

                if (partida.Estado == "EnCurso")
                {
                    return RedirectToAction(nameof(Atacar), new { partidaId });
                }

                int numeroJugador = partida.Jugador1.Id == usuarioId ? 1 : 2;

                var pendientes = await _posicionamientoService.ObtenerNoPosicionadosAsync(partidaId, numeroJugador);

                var vm = new SeleccionBarcoViewModel
                {
                    PartidaId = partidaId,
                    BarcosPendientes = pendientes.Select(b => new BarcoPendienteItemViewModel
                    {
                        BarcoId = b.Id,
                        Tipo = b.Tipo,
                        Tamano = b.Tamano
                    }).ToList()
                };

                return View(vm);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> SeleccionarCelda(int partidaId, int barcoId)
        {
            var usuarioId = UsuarioActualId();
            try
            {
                var partida = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);

                if (partida == null)
                {
                    return NotFound();
                }

                var tableroDto = await _tableroService.ConstruirTableroPosicionamientoAsync(partidaId, usuarioId);
                var tableroVm = MapearTablero(tableroDto);

                var barcoDto = await _posicionamientoService.ObtenerBarcoPorIdAsync(barcoId);

                var vm = new PosicionarBarcoViewModel
                {
                    PartidaId = partidaId,
                    BarcoId = barcoId,
                    TipoBarco = barcoDto.Tipo,
                    TamanoBarco = barcoDto.Tamano,
                    Tablero = tableroVm
                };

                return View(vm);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult SeleccionarDireccion(int partidaId, int barcoId, int fila, int columna, string tipoBarco, int tamanoBarco)
        {
            var vm = new SeleccionDireccionViewModel
            {
                PartidaId = partidaId,
                BarcoId = barcoId,
                FilaInicial = fila,
                ColumnaInicial = columna,
                TipoBarco = tipoBarco,
                TamanoBarco = tamanoBarco
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PosicionarBarco(SeleccionDireccionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View("SeleccionarDireccion", modelo);
            }

            var usuarioId = UsuarioActualId();
            var direccion = Enum.Parse<DireccionBarco>(modelo.DireccionSeleccionada!);

            try
            {
                await _posicionamientoService.PosicionarBarcoAsync(modelo.PartidaId, modelo.BarcoId, modelo.FilaInicial, modelo.ColumnaInicial, direccion, usuarioId);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (PosicionInvalidaException)
            {
                modelo.MensajeError = "Debe cambiar la celda seleccionada o la dirección, ya que con la combinación actual el barco quedaría fuera del tablero.";
                return View("SeleccionarDireccion", modelo);
            }
            catch (BarcoSuperpuestoException)
            {
                modelo.MensajeError = "Debe cambiar la celda seleccionada o la dirección, ya que con la combinación actual el barco quedaría posicionado encima de otro barco.";
                return View("SeleccionarDireccion", modelo);
            }

            return RedirectToAction(nameof(SeleccionarBarco), new { partidaId = modelo.PartidaId });
        }

        [HttpGet]
        public async Task<IActionResult> Atacar(int partidaId)
        {
            var usuarioId = UsuarioActualId();
            try
            {
                var partida = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);

                if (partida == null)
                {
                    return NotFound();
                }

                int numeroJugador = partida.Jugador1.Id == usuarioId ? 1 : 2;
                var pendientes = await _posicionamientoService.ObtenerNoPosicionadosAsync(partidaId, numeroJugador);
                if (pendientes.Any())
                {
                    return RedirectToAction(nameof(SeleccionarBarco), new { partidaId });
                }

                await _partidaService.ValidarYProcesarAbandonoAsync(partidaId);

                var partidaActualizada = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);
                if (partidaActualizada!.Estado == "Finalizada")
                {
                    return RedirectToAction(nameof(Resultado), new { partidaId });
                }

                var tableroDto = await _tableroService.ConstruirTableroAtaqueAsync(partidaId, usuarioId);
                var tableroVm = MapearTablero(tableroDto);

                var oponenteId = partida.Jugador1.Id == usuarioId ? partida.Jugador2.Id : partida.Jugador1.Id;
                var oponente = await _usuarioService.ObtenerUsuarioPorIdAsync(oponenteId);

                var vm = new AtaqueViewModel
                {
                    PartidaId = partidaId,
                    TableroAtaque = tableroVm,
                    NombreUsuarioOponente = oponente?.Username ?? string.Empty
                };

                return View(vm);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarAtaque(int partidaId, int fila, int columna)
        {
            var usuarioId = UsuarioActualId();

            try
            {
                await _ataqueService.RegistrarAtaqueAsync(partidaId, usuarioId, fila, columna);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (TurnoInvalidoException)
            {
            }
            catch (CeldaYaAtacadaException)
            {
            }

            var partida = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);
            if (partida != null && partida.Estado == "Finalizada")
            {
                return RedirectToAction(nameof(Resultado), new { partidaId });
            }

            return RedirectToAction(nameof(Atacar), new { partidaId });
        }

        [HttpGet]
        public async Task<IActionResult> VerMiTablero(int partidaId)
        {
            var usuarioId = UsuarioActualId();
            try
            {
                var partida = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);

                if (partida == null)
                {
                    return NotFound();
                }

                var tableroDto = await _tableroService.ConstruirTableroPosicionamientoAsync(partidaId, usuarioId);
                var tableroVm = MapearTablero(tableroDto);

                return View(tableroVm);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult ConfirmarRendicion(int partidaId)
        {
            return View(model: partidaId);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rendirse(int partidaId)
        {
            var usuarioId = UsuarioActualId();

            try
            {
                await _partidaService.RendirseAsync(partidaId, usuarioId);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (PartidaNoEncontradaException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Resultado(int partidaId)
        {
            var usuarioId = UsuarioActualId();
            try
            {
                var partida = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);

                if (partida == null)
                {
                    return NotFound();
                }

                int numeroJugador = partida.Jugador1.Id == usuarioId ? 1 : 2;

                var tableroPropioDto = await _tableroService.ConstruirTableroAtaqueAsync(partidaId, usuarioId);

                var oponenteId = partida.Jugador1.Id == usuarioId ? partida.Jugador2.Id : partida.Jugador1.Id;
                var oponente = await _usuarioService.ObtenerUsuarioPorIdAsync(oponenteId);
                var gano = partida.NumeroJugadorGanador == numeroJugador;

                var vm = new ResultadoPartidaViewModel
                {
                    PartidaId = partida.Id,
                    Gano = gano,
                    NombreGanador = gano ? "Yo" : oponente?.Username ?? string.Empty,
                    FechaInicio = partida.FechaInicio,
                    FechaFin = partida.FechaFin,
                    DuracionEnHoras = _partidaService.DuracionEnHoras(partida),
                    TerminoPorRendicion = partida.TerminoPorRendicion,
                    TerminoPorAbandono = partida.TerminoPorAbandono,
                    TableroAtaquePropio = MapearTablero(tableroPropioDto)
                };

                return View(vm);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> VerTableroOponente(int partidaId)
        {
            var usuarioId = UsuarioActualId();
            try
            {
                var partida = await _partidaService.ObtenerPorIdAsync(partidaId, usuarioId);

                if (partida == null)
                {
                    return NotFound();
                }

                if (partida.Estado != "Finalizada")
                {
                    throw new AccesoDenegadoException();
                }

                int numeroJugador = partida.Jugador1.Id == usuarioId ? 1 : 2;
                int numeroOponente = _turnoService.NumeroOponente(numeroJugador);

                var oponenteId = partida.Jugador1.Id == usuarioId ? partida.Jugador2.Id : partida.Jugador1.Id;

                var tableroDto = await _tableroService.ConstruirTableroAtaqueAsync(partidaId, oponenteId);
                var tableroVm = MapearTablero(tableroDto);

                return View(tableroVm);
            }
            catch (AccesoDenegadoException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}