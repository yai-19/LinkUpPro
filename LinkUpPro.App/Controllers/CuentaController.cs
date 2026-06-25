using LinkUpPro.Core.Application.Dtos.Cuenta;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.App.Controllers
{
    public class CuentaController : Controller
    {
        private readonly ICuentaService _cuentaService;
        private readonly IFileStorageService _fileStorageService;

        public CuentaController(ICuentaService cuentaService, IFileStorageService fileStorageService)
        {
            _cuentaService = cuentaService;
            _fileStorageService = fileStorageService;
        }



        private string ObtenerOrigen() =>
            $"{Request.Scheme}://{Request.Host}";





        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View("Acceso", new AuthViewModel { ActivePanel = "login" });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AuthViewModel authModelo)
        {
            var modelo = authModelo.LoginModel;

            ModelState.Clear();
            if (!TryValidateModel(modelo, nameof(AuthViewModel.LoginModel)))
            {
                authModelo.ActivePanel = "login";
                return View("Acceso", authModelo);
            }

            var respuesta = await _cuentaService.AutenticarAsync(new LoginRequest
            {
                NombreUsuario = modelo.NombreUsuario,
                Contrasena = modelo.Contrasena,
                MantenerSesionIniciada = modelo.MantenerSesionIniciada
            });

            if (respuesta.TieneError)
            {
                ModelState.AddModelError("LoginModel.NombreUsuario", respuesta.Error!);
                authModelo.ActivePanel = "login";
                return View("Acceso", authModelo);
            }

            return RedirectToAction("Index", "Publicacion");
        }



        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _cuentaService.CerrarSesionAsync();
            return RedirectToAction("Login");
        }



        [AllowAnonymous]
        public IActionResult Registro()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View("Acceso", new AuthViewModel { ActivePanel = "register" });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(AuthViewModel authModelo, IFormFile? FotoPerfil)
        {
            var modelo = authModelo.RegistroModel;
            ModelState.Clear();
            if (!TryValidateModel(modelo, nameof(AuthViewModel.RegistroModel)))
            {
                authModelo.ActivePanel = "register";
                return View("Acceso", authModelo);
            }

            string? fotoUrl = null;
            if (FotoPerfil == null || FotoPerfil.Length == 0)
            {
                ModelState.AddModelError("FotoPerfil", "La foto de perfil es requerida.");
                authModelo.ActivePanel = "register";
                return View("Acceso", authModelo);
            }

            try
            {
                fotoUrl = await _fileStorageService.SaveImageAsync(FotoPerfil, "perfiles");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("FotoPerfil", ex.Message);
                authModelo.ActivePanel = "register";
                return View("Acceso", authModelo);
            }

            var respuesta = await _cuentaService.RegistrarAsync(new RegistroRequest
            {
                Nombre = modelo.Nombre,
                Apellidos = modelo.Apellidos,
                Telefono = modelo.Telefono,
                CorreoElectronico = modelo.CorreoElectronico,
                NombreUsuario = modelo.NombreUsuario,
                Contrasena = modelo.Contrasena,
                FotoPerfilUrl = fotoUrl
            }, ObtenerOrigen());

            if (respuesta.TieneError)
            {
                foreach (var error in respuesta.Errores)
                    ModelState.AddModelError("RegistroModel.NombreUsuario", error);
                authModelo.ActivePanel = "register";
                return View("Acceso", authModelo);
            }

            return RedirectToAction("CuentaCreada");
        }

        [AllowAnonymous]
        public IActionResult CuentaCreada() => View();



        [AllowAnonymous]
        public async Task<IActionResult> ConfirmarCuenta(string usuarioId, string token)
        {
            if (string.IsNullOrEmpty(usuarioId) || string.IsNullOrEmpty(token))
            {
                return View(new ConfirmarCuentaResponse
                {
                    Exitoso = false,
                    Mensaje = "El enlace de activación no es válido o ya fue utilizado."
                });
            }

            var resultado = await _cuentaService.ConfirmarCuentaAsync(usuarioId, token);
            return View(resultado);
        }



        [AllowAnonymous]
        public IActionResult ReenviarConfirmacion() =>
            View(new ReenviarConfirmacionViewModel());

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReenviarConfirmacion(ReenviarConfirmacionViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var mensaje = await _cuentaService.ReenviarConfirmacionAsync(new ReenviarConfirmacionRequest
            {
                NombreUsuario = modelo.NombreUsuario,
                Origen = ObtenerOrigen()
            });

            ViewBag.Mensaje = mensaje;
            return View(new ReenviarConfirmacionViewModel());
        }



        [AllowAnonymous]
        public IActionResult OlvideContrasena() =>
            View(new OlvideContrasenaViewModel());

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OlvideContrasena(OlvideContrasenaViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var mensaje = await _cuentaService.OlvideContrasenaAsync(new OlvideContrasenaRequest
            {
                NombreUsuario = modelo.NombreUsuario,
                Origen = ObtenerOrigen()
            });

            ViewBag.Mensaje = mensaje;
            return View(new OlvideContrasenaViewModel());
        }



        [AllowAnonymous]
        public IActionResult RestablecerContrasena(string usuarioId, string token) =>
            View(new RestablecerContrasenaViewModel { UsuarioId = usuarioId, Token = token });

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestablecerContrasena(RestablecerContrasenaViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var respuesta = await _cuentaService.RestablecerContrasenaAsync(new RestablecerContrasenaRequest
            {
                UsuarioId = modelo.UsuarioId,
                Token = modelo.Token,
                NuevaContrasena = modelo.NuevaContrasena
            });

            if (respuesta.TieneError)
            {
                foreach (var error in respuesta.Errores)
                    ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["Exito"] = "Su contraseña fue restablecida correctamente. Ya puede iniciar sesión.";
            return RedirectToAction("Login");
        }



        [AllowAnonymous]
        public IActionResult AccesoDenegado() => View();
    }
}