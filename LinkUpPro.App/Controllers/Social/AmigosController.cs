using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace LinkUpPro.WebApp.Controllers.Social
{
    [Authorize]
    public class AmigosController : Controller
    {
        private readonly IAmistadService _amistadService;
        private readonly IPublicacionService _publicacionService;
        private readonly IComentarioService _comentarioService;
        private readonly IRespuestaService _respuestaService;
        private readonly IReaccionService _reaccionService;
        private readonly INotificacionService _notificacionService;

        public AmigosController(
            IAmistadService amistadService,
            IPublicacionService publicacionService,
            IComentarioService comentarioService,
            IRespuestaService respuestaService,
            IReaccionService reaccionService,
            INotificacionService notificacionService)
        {
            _amistadService = amistadService;
            _publicacionService = publicacionService;
            _comentarioService = comentarioService;
            _respuestaService = respuestaService;
            _reaccionService = reaccionService;
            _notificacionService = notificacionService;
        }

        private string UsuarioActualId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index(FeedFiltroViewModel? filtros)
        {
            filtros ??= new FeedFiltroViewModel();

            if (filtros.FechaDesde.HasValue && filtros.FechaHasta.HasValue
                && filtros.FechaDesde > filtros.FechaHasta)
            {
                ModelState.AddModelError("", "La fecha inicial no puede ser posterior a la fecha final.");
            }

            var amigosIds = await _amistadService.ObtenerIdsAmigosActivosAsync(UsuarioActualId);
            ViewBag.TotalAmigos = amigosIds.Count;

            var feedAmigos = ModelState.IsValid
                ? await _publicacionService.ObtenerFeedDetalladoAsync(UsuarioActualId, filtros)
                : await _publicacionService.ObtenerFeedDetalladoAsync(UsuarioActualId, new FeedFiltroViewModel());

            var soloDeAmigos = feedAmigos
                .Where(f => f.Publicacion.UsuarioId != UsuarioActualId
                    && f.Publicacion.Privacidad == Privacidad.SoloAmigos)
                .ToList();

            ViewBag.PublicacionesDisponibles = soloDeAmigos.Count;
            ViewBag.Filtros = filtros;
            ViewBag.AmigosIds = amigosIds;

            var amigos = await _amistadService.ObtenerAmigosConDatosAsync(UsuarioActualId, filtros.TextoBusquedaAmigo);
            ViewBag.Amigos = amigos;

            return View(soloDeAmigos);
        }

        public async Task<IActionResult> Perfil(string amigoId)
        {
            if (string.IsNullOrEmpty(amigoId))
                return RedirectToAction(nameof(Index));

            var esAmigo = await _amistadService.ExisteAmistadActivaAsync(UsuarioActualId, amigoId);
            if (!esAmigo)
            {
                TempData["Error"] = "No posee permisos para visualizar el perfil de este usuario.";
                return RedirectToAction(nameof(Index));
            }

            var amigosEnComun = await _amistadService.CalcularAmigosEnComunAsync(UsuarioActualId, amigoId);

            var publicacionesAmigo = await _publicacionService.ObtenerFeedDetalladoAsync(
                amigoId, new FeedFiltroViewModel());

            var soloAmigos = publicacionesAmigo
                .Where(f => f.Publicacion.UsuarioId == amigoId 
                    && !f.Publicacion.EstaEliminada
                    && f.Publicacion.Privacidad == Privacidad.SoloAmigos)
                .ToList();

            ViewBag.AmigoId = amigoId;
            ViewBag.AmigosEnComun = amigosEnComun.Count;
            ViewBag.AmigosEnComunLista = amigosEnComun;

            return View(soloAmigos);
        }


        public async Task<IActionResult> EliminarAmigo(string amigoId)
        {
            if (string.IsNullOrEmpty(amigoId))
                return RedirectToAction(nameof(Index));

            var esAmigo = await _amistadService.ExisteAmistadActivaAsync(UsuarioActualId, amigoId);
            if (!esAmigo)
            {
                TempData["Error"] = "La amistad seleccionada ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AmigoId = amigoId;
            return View();
        }

        [HttpPost, ActionName("EliminarAmigo")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarAmigoConfirmado(string amigoId)
        {
            var amistad = await _amistadService.ObtenerAmistadAsync(UsuarioActualId, amigoId);
            if (amistad == null)
            {
                TempData["Error"] = "La amistad seleccionada ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            amistad.Estado = EstadoAmistad.Eliminada;
            amistad.FechaEliminacion = DateTime.Now;
            await _amistadService.UpdateAsync(amistad, amistad.Id);

            TempData["Exito"] = "La amistad fue eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comentar(ComentarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "El comentario no puede estar vacío o superar los 500 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var publicacion = await _publicacionService.GetByIdAsync(model.PublicacionId);
            if (publicacion == null)
            {
                TempData["Error"] = "La publicación ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            var esAmigo = await _amistadService.ExisteAmistadActivaAsync(UsuarioActualId, publicacion.UsuarioId);
            if (!esAmigo)
            {
                TempData["Error"] = "No posee permisos para interactuar con esta publicación.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _comentarioService.CrearComentarioAsync(model, UsuarioActualId);
            if (resultado == null)
            {
                TempData["Error"] = "No fue posible agregar el comentario.";
                return RedirectToAction(nameof(Index));
            }

            await _notificacionService.EnviarNotificacionAsync(
                UsuarioActualId,
                publicacion.UsuarioId,
                TipoNotificacion.Comentario,
                "comentó tu publicación.",
                publicacion.Id);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Responder(RespuestaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "La respuesta no puede estar vacía o superar los 500 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _respuestaService.CrearRespuestaAsync(model, UsuarioActualId);
            if (resultado == null)
            {
                TempData["Error"] = "No fue posible agregar la respuesta.";
                return RedirectToAction(nameof(Index));
            }

            if (model.RespuestaPadreId.HasValue)
            {
                var respuestaPadre = await _respuestaService.GetByIdAsync(model.RespuestaPadreId.Value);
                if (respuestaPadre != null)
                {
                    await _notificacionService.EnviarNotificacionAsync(
                        UsuarioActualId,
                        respuestaPadre.UsuarioId,
                        TipoNotificacion.Respuesta,
                        "respondió tu respuesta.",
                        null);
                }
            }
            else
            {
                var comentario = await _comentarioService.GetByIdAsync(model.ComentarioId);
                if (comentario != null)
                {
                    await _notificacionService.EnviarNotificacionAsync(
                        UsuarioActualId,
                        comentario.UsuarioId,
                        TipoNotificacion.Respuesta,
                        "respondió tu comentario.",
                        null);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reaccionar(ReaccionViewModel model)
        {
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            var publicacion = await _publicacionService.GetByIdAsync(model.PublicacionId);
            if (publicacion == null)
            {
                if (isAjax) return Json(new { success = false, message = "La publicación ya no se encuentra disponible." });
                TempData["Error"] = "La publicación ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            var esAmigo = await _amistadService.ExisteAmistadActivaAsync(UsuarioActualId, publicacion.UsuarioId);
            if (!esAmigo)
            {
                if (isAjax) return Json(new { success = false, message = "No posee permisos para interactuar con esta publicación." });
                TempData["Error"] = "No posee permisos para interactuar con esta publicación.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _reaccionService.RegistrarOActualizarAsync(model, UsuarioActualId);
            bool removed = resultado == null;

            if (!removed)
            {
                await _notificacionService.EnviarNotificacionAsync(
                    UsuarioActualId,
                    publicacion.UsuarioId,
                    TipoNotificacion.Reaccion,
                    $"reaccionó con {model.TipoReaccion} a tu publicación.",
                    publicacion.Id);
            }

            if (isAjax) return Json(new { success = true, removed = removed, type = model.TipoReaccion });
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarReaccion(int publicacionId)
        {
            await _reaccionService.EliminarReaccionAsync(publicacionId, UsuarioActualId);
            return RedirectToAction(nameof(Index));
        }
    }
}