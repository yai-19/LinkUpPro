using LinkUpPro.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinkUpPro.App.Controllers
{
    [Authorize]
    public class SolicitudesController : Controller
    {
        private readonly ISolicitudAmistadService _solicitudService;

        public SolicitudesController(ISolicitudAmistadService solicitudService)
        {
            _solicitudService = solicitudService;
        }

        private string UsuarioId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;


        public async Task<IActionResult> Index()
        {
            var uid = UsuarioId();
            ViewBag.Pendientes = await _solicitudService.ObtenerPendientesRecibidosAsync(uid);
            ViewBag.Enviadas = await _solicitudService.ObtenerEnviadasAsync(uid);

            if (TempData["Exito"] != null) ViewBag.Exito = TempData["Exito"];
            if (TempData["Error"] != null) ViewBag.ErrorMsg = TempData["Error"];

            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Nueva(string? buscar, string? limpiar)
        {

            var filtro = string.IsNullOrEmpty(limpiar) ? buscar : null;
            var uid = UsuarioId();
            ViewBag.Usuarios = await _solicitudService.ObtenerUsuariosDisponiblesAsync(uid, filtro);
            ViewBag.Buscar = filtro;
            return View();
        }

        [HttpPost]
        [ActionName("Nueva")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NuevaPost(string? receptorId, string? buscar)
        {
            var uid = UsuarioId();

            if (string.IsNullOrEmpty(receptorId))
            {
                ModelState.AddModelError(string.Empty, "Debe seleccionar un usuario para enviar la solicitud de amistad.");
                ViewBag.Usuarios = await _solicitudService.ObtenerUsuariosDisponiblesAsync(uid, buscar);
                ViewBag.Buscar = buscar;
                return View();
            }

            var resultado = await _solicitudService.EnviarSolicitudAsync(uid, receptorId);

            if (!resultado.Exitoso)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                ViewBag.Usuarios = await _solicitudService.ObtenerUsuariosDisponiblesAsync(uid, buscar);
                ViewBag.Buscar = buscar;
                return View();
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> AmigosEnComun(int solicitudId)
        {
            var uid = UsuarioId();
            var amigos = await _solicitudService.ObtenerAmigosEnComunAsync(solicitudId.ToString(), uid);
            ViewBag.Amigos = amigos;
            ViewBag.SolicitudId = solicitudId;
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmarAceptar(int id)
        {
            var info = await _solicitudService.ObtenerParaConfirmacionAsync(id, UsuarioId());
            if (info == null || info.Accion != "Aceptar")
                return RedirectToAction("Index");
            return View(info);
        }

        [HttpPost, ActionName("ConfirmarAceptar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarAceptarPost(int id)
        {
            var resultado = await _solicitudService.AceptarSolicitudAsync(id, UsuarioId());
            if (!resultado.Exitoso)
            {
                TempData["Error"] = resultado.Mensaje;
            }
            else
            {
                TempData["Exito"] = resultado.Mensaje;
            }
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmarRechazar(int id)
        {
            var info = await _solicitudService.ObtenerParaConfirmacionAsync(id, UsuarioId());
            if (info == null) return RedirectToAction("Index");
            info.Accion = "Rechazar";
            return View(info);
        }

        [HttpPost, ActionName("ConfirmarRechazar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarRechazarPost(int id)
        {
            var resultado = await _solicitudService.RechazarSolicitudAsync(id, UsuarioId());
            TempData[resultado.Exitoso ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmarCancelar(int id)
        {
            var info = await _solicitudService.ObtenerParaConfirmacionAsync(id, UsuarioId());
            if (info == null || info.Accion != "Cancelar") return RedirectToAction("Index");
            return View(info);
        }

        [HttpPost, ActionName("ConfirmarCancelar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarCancelarPost(int id)
        {
            var resultado = await _solicitudService.CancelarSolicitudAsync(id, UsuarioId());
            TempData[resultado.Exitoso ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmarEliminarHistorial(int id)
        {
            var info = await _solicitudService.ObtenerParaConfirmacionAsync(id, UsuarioId());
            if (info == null || info.Accion != "Eliminar") return RedirectToAction("Index");
            return View(info);
        }

        [HttpPost, ActionName("ConfirmarEliminarHistorial")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminarHistorialPost(int id)
        {
            var resultado = await _solicitudService.EliminarDelHistorialAsync(id, UsuarioId());
            TempData[resultado.Exitoso ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction("Index");
        }
    }
}
