using LinkUpPro.Core.Application.Interfaces.Social;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinkUpPro.WebApp.Controllers.Social
{
    [Authorize]
    public class NotificacionController : Controller
    {
        private readonly INotificacionService _notificacionService;

        public NotificacionController(INotificacionService notificacionService)
        {
            _notificacionService = notificacionService;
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
    }
}