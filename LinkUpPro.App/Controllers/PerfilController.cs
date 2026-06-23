using LinkUpPro.Core.Application.Dtos.Cuenta;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinkUpPro.App.Controllers
{
    [Authorize]
    public class PerfilController : Controller
    {
        private readonly ICuentaService _cuentaService;

        public PerfilController(ICuentaService cuentaService)
        {
            _cuentaService = cuentaService;
        }



        private string ObtenerUsuarioId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private static readonly string[] _extensionesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };


        private async Task<(string? url, string? error)> GuardarFotoAsync(IFormFile foto)
        {
            var extension = Path.GetExtension(foto.FileName).ToLowerInvariant();

            if (!_extensionesPermitidas.Contains(extension))
                return (null, "El archivo seleccionado no tiene un formato de imagen válido.");

            if (foto.Length > 5 * 1024 * 1024)
                return (null, "La imagen seleccionada no puede superar los 5 MB.");

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "perfiles");
            Directory.CreateDirectory(carpeta);

            try
            {
                using var stream = new FileStream(Path.Combine(carpeta, nombreArchivo), FileMode.Create);
                await foto.CopyToAsync(stream);
                return ($"/img/perfiles/{nombreArchivo}", null);
            }
            catch
            {
                return (null, "No fue posible actualizar la foto de perfil. Inténtelo nuevamente.");
            }
        }



        public async Task<IActionResult> Index()
        {
            var usuarioId = ObtenerUsuarioId();
            var perfil = await _cuentaService.ObtenerPerfilAsync(usuarioId);

            if (perfil == null) return RedirectToAction("Login", "Cuenta");

            var modelo = new PerfilViewModel
            {
                Id = perfil.Id,
                CorreoElectronico = perfil.Email,
                NombreUsuario = perfil.NombreUsuario,
                FotoPerfilURL = perfil.FotoPerfilURL,
                Nombre = perfil.Nombre,
                Apellidos = perfil.Apellidos,
                Telefono = perfil.Telefono

            };

            return View(modelo);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PerfilViewModel modelo, IFormFile? FotoPerfil)
        {

            if (modelo.Id != ObtenerUsuarioId())
            {
                ModelState.AddModelError(string.Empty, "No posee permisos para modificar este perfil.");
                return View(modelo);
            }

            if (!ModelState.IsValid)
            {

                await RecargarSoloLectura(modelo);
                return View(modelo);
            }


            bool algunaCampo = !string.IsNullOrWhiteSpace(modelo.ContrasenaActual)
                            || !string.IsNullOrWhiteSpace(modelo.NuevaContrasena)
                            || !string.IsNullOrWhiteSpace(modelo.ConfirmarNuevaContrasena);

            if (algunaCampo)
            {
                if (string.IsNullOrWhiteSpace(modelo.ContrasenaActual)
                 || string.IsNullOrWhiteSpace(modelo.NuevaContrasena)
                 || string.IsNullOrWhiteSpace(modelo.ConfirmarNuevaContrasena))
                {
                    ModelState.AddModelError(string.Empty,
                        "Para cambiar su contraseña debe completar la contraseña actual, la nueva contraseña y su confirmación.");
                    await RecargarSoloLectura(modelo);
                    return View(modelo);
                }

                if (modelo.NuevaContrasena != modelo.ConfirmarNuevaContrasena)
                {
                    ModelState.AddModelError(string.Empty, "La nueva contraseña y su confirmación no coinciden.");
                    await RecargarSoloLectura(modelo);
                    return View(modelo);
                }
            }


            string? nuevaFotoUrl = null;
            if (FotoPerfil != null && FotoPerfil.Length > 0)
            {
                var (url, error) = await GuardarFotoAsync(FotoPerfil);
                if (error != null)
                {
                    ModelState.AddModelError(string.Empty, error);
                    await RecargarSoloLectura(modelo);
                    return View(modelo);
                }
                nuevaFotoUrl = url;
            }


            var peticion = new ActualizarPerfilRequest
            {
                UsuarioId = modelo.Id,
                Nombre = modelo.Nombre!.Trim(),
                Apellidos = modelo.Apellidos!.Trim(),
                Telefono = modelo.Telefono!.Trim(),
                NuevaFotoUrl = nuevaFotoUrl,
                FotoAnteriorUrl = modelo.FotoPerfilURL,
                ContrasenaActual = modelo.ContrasenaActual,
                NuevaContrasena = modelo.NuevaContrasena,
                ConfirmacionNuevaContrasena = modelo.ConfirmarNuevaContrasena
            };

            var respuesta = await _cuentaService.ActualizarPerfilAsync(peticion);

            if (respuesta.TieneError)
            {
                foreach (var error in respuesta.Errores)
                    ModelState.AddModelError(string.Empty, error);


                if (nuevaFotoUrl != null)
                    EliminarFotoLocal(nuevaFotoUrl);

                await RecargarSoloLectura(modelo);
                return View(modelo);
            }


            if (respuesta.SeActualizoContrasena)
            {

                TempData["Exito"] = "Su perfil y contraseña fueron actualizados correctamente. Inicie sesión nuevamente.";
                return RedirectToAction("Login", "Cuenta");
            }


            TempData["Exito"] = "Su perfil fue actualizado correctamente.";
            return RedirectToAction("Index");
        }



        private async Task RecargarSoloLectura(PerfilViewModel modelo)
        {

            var perfil = await _cuentaService.ObtenerPerfilAsync(modelo.Id);
            if (perfil != null)
            {
                modelo.CorreoElectronico = perfil.Email;
                modelo.NombreUsuario = perfil.NombreUsuario;
                modelo.FotoPerfilURL = perfil.FotoPerfilURL;
            }


            modelo.ContrasenaActual = null;
            modelo.NuevaContrasena = null;
            modelo.ConfirmarNuevaContrasena = null;
        }

        private static void EliminarFotoLocal(string urlRelativa)
        {
            try
            {
                var ruta = Path.Combine(
                    Directory.GetCurrentDirectory(), "wwwroot",
                    urlRelativa.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(ruta)) System.IO.File.Delete(ruta);

            }
            catch { /* no es crítico */ }
        }
    }
}
