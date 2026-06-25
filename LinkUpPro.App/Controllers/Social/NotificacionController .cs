using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.Services.Social;
using LinkUpPro.Core.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinkUpPro.WebApp.Controllers.Social
{
    [Authorize]
    public class NotificacionController : Controller
    {
        private readonly INotificacionService _notificacionService;
        private readonly IPublicacionService _publicacionService;
        private readonly IAmistadService _amistadService;

        public NotificacionController(
            INotificacionService notificacionService,
            IPublicacionService publicacionService,
            IAmistadService amistadService)
        {
            _notificacionService = notificacionService;
            _publicacionService = publicacionService;
            _amistadService = amistadService;
        }

        private string UsuarioActualId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var notificaciones = await _notificacionService.ObtenerMisNotificacionesAsync(UsuarioActualId);
            return View(notificaciones);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarComoLeida(int id)
        {
            await _notificacionService.MarcarComoLeidaAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarTodasComoLeidas()
        {
            await _notificacionService.MarcarTodasComoLeidasAsync(UsuarioActualId);
            TempData["Exito"] = "Todas las notificaciones fueron marcadas como leídas.";
            return RedirectToAction(nameof(Index));
        }
     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IrAContenido(int id)
        {
            var notificacion = await _notificacionService.GetByIdAsync(id);
            if (notificacion == null || notificacion.UsuarioDestinoId != UsuarioActualId)
                return RedirectToAction(nameof(Index));

            await _notificacionService.MarcarComoLeidaAsync(id);

            if (notificacion.PublicacionId.HasValue)
            {
                var publicacion = await _publicacionService.GetByIdAsync(notificacion.PublicacionId.Value);

                if (publicacion == null || publicacion.EstaEliminada)
                {
                    TempData["Error"] = "La publicación ya no está disponible.";
                    return RedirectToAction(nameof(Index));
                }

                if (publicacion.UsuarioId != UsuarioActualId)
                {
                    var esAmigo = await _amistadService.ExisteAmistadActivaAsync(UsuarioActualId, publicacion.UsuarioId);
                    if (!esAmigo)
                    {
                        TempData["Error"] = "Ya no tienes acceso a este contenido.";
                        return RedirectToAction(nameof(Index));
                    }

                    if (publicacion.Privacidad == Privacidad.SoloYo)
                    {
                        TempData["Error"] = "Este contenido es privado.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                return RedirectToAction("Detalle", "Publicacion", new { id = notificacion.PublicacionId.Value });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}