using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinkUpPro.WebApp.Controllers.Social
{
    [Authorize]
    public class PublicacionController : Controller
    {
        private readonly IPublicacionService _publicacionService;
        private readonly IComentarioService _comentarioService;
        private readonly IRespuestaService _respuestaService;
        private readonly IReaccionService _reaccionService;
        private readonly INotificacionService _notificacionService;

        public PublicacionController(
            IPublicacionService publicacionService,
            IComentarioService comentarioService,
            IRespuestaService respuestaService,
            IReaccionService reaccionService,
            INotificacionService notificacionService)
        {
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

            var feed = ModelState.IsValid
                ? await _publicacionService.ObtenerFeedDetalladoAsync(UsuarioActualId, filtros)
                : await _publicacionService.ObtenerFeedDetalladoAsync(UsuarioActualId, new FeedFiltroViewModel());

            ViewBag.Filtros = filtros;
            return View(feed);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var filtro = new FeedFiltroViewModel { PublicacionIdFiltro = id };
            var feed = await _publicacionService.ObtenerFeedDetalladoAsync(UsuarioActualId, filtro);
            var publicacion = feed.FirstOrDefault();

            if (publicacion == null)
            {
                TempData["Error"] = "La publicación no se encuentra disponible o no tienes permisos para verla.";
                return RedirectToAction("Index");
            }

            return View(publicacion);
        }


        public IActionResult Crear()
        {
            return View(new PublicacionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(PublicacionViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var resultado = await _publicacionService.CrearConMediosAsync(model, UsuarioActualId);
                if (resultado == null)
                {
                    ModelState.AddModelError("", "Ocurrió un error al crear la publicación. Inténtelo nuevamente.");
                    return View(model);
                }

                TempData["Exito"] = "La publicación fue creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }


        public async Task<IActionResult> Editar(int id)
        {
            var dto = await _publicacionService.GetByIdAsync(id);
            if (dto == null) return RedirectToAction(nameof(Index));

            if (dto.UsuarioId != UsuarioActualId)
            {
                TempData["Error"] = "No posee permisos para editar esta publicación.";
                return RedirectToAction(nameof(Index));
            }

            var model = new PublicacionViewModel
            {
                Id = dto.Id,
                Contenido = dto.Contenido,
                TipoContenido = dto.TipoContenido,
                EnlaceYouTube = dto.EnlaceYouTube,
                Privacidad = dto.Privacidad,
                PermiteComentarios = dto.PermiteComentarios,
                RutaImagenActual = dto.RutaImagen
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, PublicacionViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var resultado = await _publicacionService.EditarConMediosAsync(id, model, UsuarioActualId);
                if (resultado == null)
                {
                    TempData["Error"] = "No posee permisos para editar esta publicación.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Exito"] = "La publicación fue actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

      
        public async Task<IActionResult> Eliminar(int id)
        {
            var dto = await _publicacionService.GetByIdAsync(id);
            if (dto == null) return RedirectToAction(nameof(Index));

            if (dto.UsuarioId != UsuarioActualId)
            {
                TempData["Error"] = "No posee permisos para eliminar esta publicación.";
                return RedirectToAction(nameof(Index));
            }

            return View(dto);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var eliminada = await _publicacionService.EliminarPublicacionAsync(id, UsuarioActualId);
            if (!eliminada)
            {
                TempData["Error"] = "No posee permisos para eliminar esta publicación.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Exito"] = "La publicación fue eliminada correctamente.";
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

            var resultado = await _comentarioService.CrearComentarioAsync(model, UsuarioActualId);
            if (resultado == null)
            {
                TempData["Error"] = "No fue posible agregar el comentario.";
                return RedirectToAction(nameof(Index));
            }

       
            var publicacion = await _publicacionService.GetByIdAsync(model.PublicacionId);
            if (publicacion != null)
            {
                await _notificacionService.EnviarNotificacionAsync(
                    UsuarioActualId,
                    publicacion.UsuarioId,
                    TipoNotificacion.Comentario,
                    $"comentó tu publicación.",
                    publicacion.Id);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarComentario(ComentarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "El comentario no puede estar vacío o superar los 500 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _comentarioService.EditarComentarioAsync(model.Id, model, UsuarioActualId);
            if (resultado == null)
                TempData["Error"] = "No posee permisos para editar este contenido.";
            else
                TempData["Exito"] = "Comentario actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarComentario(int id)
        {
            var eliminado = await _comentarioService.EliminarComentarioAsync(id, UsuarioActualId);
            if (!eliminado)
                TempData["Error"] = "No posee permisos para eliminar este contenido.";
            else
                TempData["Exito"] = "Comentario eliminado correctamente.";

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
                        $"respondió tu respuesta.",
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
                        $"respondió tu comentario.",
                        null);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarRespuesta(RespuestaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "La respuesta no puede estar vacía o superar los 500 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _respuestaService.EditarRespuestaAsync(model.Id, model, UsuarioActualId);
            if (resultado == null)
                TempData["Error"] = "No posee permisos para editar este contenido.";
            else
                TempData["Exito"] = "Respuesta actualizada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarRespuesta(int id)
        {
            var eliminada = await _respuestaService.EliminarRespuestaAsync(id, UsuarioActualId);
            if (!eliminada)
                TempData["Error"] = "No posee permisos para eliminar este contenido.";
            else
                TempData["Exito"] = "Respuesta eliminada correctamente.";

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reaccionar(ReaccionViewModel model)
        {
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            var resultado = await _reaccionService.RegistrarOActualizarAsync(model, UsuarioActualId);

            bool removed = resultado == null;

            if (!removed)
            {
                var publicacion = await _publicacionService.GetByIdAsync(model.PublicacionId);
                if (publicacion != null)
                {
                    await _notificacionService.EnviarNotificacionAsync(
                        UsuarioActualId,
                        publicacion.UsuarioId,
                        TipoNotificacion.Reaccion,
                        $"reaccionó con {model.TipoReaccion} a tu publicación.",
                        publicacion.Id);
                }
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