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
        private readonly IFileStorageService _fileStorageService;

        public PerfilController(ICuentaService cuentaService, IFileStorageService fileStorageService)
        {
            _cuentaService = cuentaService;
            _fileStorageService = fileStorageService;
        }



        private string ObtenerUsuarioId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;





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





            string? nuevaFotoUrl = null;
            if (FotoPerfil != null && FotoPerfil.Length > 0)
            {
                try
                {
                    nuevaFotoUrl = await _fileStorageService.SaveImageAsync(FotoPerfil, "perfiles");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    await RecargarSoloLectura(modelo);
                    return View(modelo);
                }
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
                    await _fileStorageService.DeleteImageAsync(nuevaFotoUrl);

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


    }
}
