using LinkUpPro.Core.Application.Dtos.Cuenta;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using System.Text;

namespace LinkUpPro.Infrastructure.Identity.Service
{
    public class CuentaService : ICuentaService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IMemoryCache _cache;

        public CuentaService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IEmailService emailService,
            IMemoryCache cache)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _cache = cache;
        }



        public async Task<AutenticacionResponse> AutenticarAsync(LoginRequest peticion)
        {
            var respuesta = new AutenticacionResponse();

            var usuario = await _userManager.FindByNameAsync(peticion.NombreUsuario!);
            if (usuario == null)
            {

                respuesta.TieneError = true;
                respuesta.Error = "El nombre de usuario o la contraseña son incorrectos.";
                return respuesta;
            }


            if (await _userManager.IsLockedOutAsync(usuario))
            {
                respuesta.TieneError = true;
                respuesta.EstaBloqueado = true;
                respuesta.Error = "La cuenta se encuentra bloqueada temporalmente debido a varios intentos fallidos. Inténtelo nuevamente en 15 minutos o restablezca su contraseña.";
                return respuesta;
            }


            if (!usuario.EstaActivo)
            {
                respuesta.TieneError = true;
                respuesta.NoEstaActivo = true;
                respuesta.Error = "Su cuenta se encuentra inactiva. Debe activarla mediante el enlace enviado a su correo electrónico.";
                return respuesta;
            }


            var resultadoAuth = await _signInManager.CheckPasswordSignInAsync(usuario, peticion.Contrasena!, lockoutOnFailure: true);

            if (resultadoAuth.IsLockedOut)
            {
                respuesta.TieneError = true;
                respuesta.EstaBloqueado = true;
                respuesta.Error = "La cuenta se encuentra bloqueada temporalmente debido a varios intentos fallidos. Inténtelo nuevamente en 15 minutos o restablezca su contraseña.";
                return respuesta;
            }

            if (!resultadoAuth.Succeeded)
            {
                respuesta.TieneError = true;
                respuesta.Error = "El nombre de usuario o la contraseña son incorrectos.";
                return respuesta;
            }


            var authProperties = new Microsoft.AspNetCore.Authentication.AuthenticationProperties
            {
                IsPersistent = peticion.MantenerSesionIniciada,
                ExpiresUtc = peticion.MantenerSesionIniciada 
                    ? DateTimeOffset.UtcNow.AddDays(7) 
                    : DateTimeOffset.UtcNow.AddMinutes(30)
            };

            await _signInManager.SignInAsync(usuario, authProperties);

            return respuesta;
        }



        public async Task CerrarSesionAsync()
        {
            await _signInManager.SignOutAsync();
        }



        public async Task<RegistroResponse> RegistrarAsync(RegistroRequest peticion, string origen)
        {
            var respuesta = new RegistroResponse();


            var usuarioExistente = await _userManager.FindByNameAsync(peticion.NombreUsuario!);
            if (usuarioExistente != null)
            {
                respuesta.TieneError = true;
                respuesta.Errores.Add("Este nombre de usuario ya se encuentra registrado.");
                return respuesta;
            }


            var emailExistente = await _userManager.FindByEmailAsync(peticion.CorreoElectronico!);
            if (emailExistente != null)
            {
                respuesta.TieneError = true;
                respuesta.Errores.Add("Este correo electrónico ya se encuentra registrado.");
                return respuesta;
            }

            var usuario = new AppUser
            {
                Email = peticion.CorreoElectronico,
                UserName = peticion.NombreUsuario,
                Nombre = peticion.Nombre!,
                Apellidos = peticion.Apellidos!,
                PhoneNumber = peticion.Telefono,
                FotoPerfilURL = peticion.FotoPerfilUrl,
                EstaActivo = false
            };

            var resultado = await _userManager.CreateAsync(usuario, peticion.Contrasena!);
            if (!resultado.Succeeded)
            {
                respuesta.TieneError = true;
                respuesta.Errores.AddRange(resultado.Errors.Select(e => e.Description));
                return respuesta;
            }


            var urlActivacion = await ObtenerUrlActivacionAsync(usuario, origen);
            Console.WriteLine($"[ACTIVATION LINK FOR {usuario.UserName}]: {urlActivacion}");
            var html = GenerarPlantillaCorreo(
                $"¡Hola, {usuario.Nombre} {usuario.Apellidos}! 👋",
                "Gracias por registrarte en <strong style='color:#818cf8;'>LinkUpPro</strong>. Estás a un solo paso de activar tu cuenta y comenzar a conectar con profesionales de todo el mundo.",
                "Activar mi cuenta",
                urlActivacion,
                "Este enlace expira en 1 hora. Si no solicitaste esta cuenta, puedes ignorar este mensaje de forma segura."
            );

            await _emailService.EnviarAsync(
                usuario.Email!,
                "Confirma tu cuenta — LinkUpPro",
                html);

            return respuesta;
        }



        public async Task<ConfirmarCuentaResponse> ConfirmarCuentaAsync(string usuarioId, string token)
        {
            var usuario = await _userManager.FindByIdAsync(usuarioId);
            if (usuario == null)
            {
                return new ConfirmarCuentaResponse
                {
                    Exitoso = false,
                    Mensaje = "El enlace de activación no es válido o ya fue utilizado."
                };
            }


            var tokenDecodificado = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var resultado = await _userManager.ConfirmEmailAsync(usuario, tokenDecodificado);

            if (!resultado.Succeeded)
            {
                return new ConfirmarCuentaResponse
                {
                    Exitoso = false,
                    Mensaje = "El enlace de activación no es válido o ya fue utilizado."
                };
            }


            usuario.EstaActivo = true;
            await _userManager.UpdateAsync(usuario);

            return new ConfirmarCuentaResponse
            {
                Exitoso = true,
                Mensaje = "Su cuenta fue activada correctamente. Ya puede iniciar sesión."
            };
        }



        public async Task<string> ReenviarConfirmacionAsync(ReenviarConfirmacionRequest peticion)
        {

            const string mensajeGenerico = "Si la cuenta existe y todavía no ha sido activada, recibirá un nuevo enlace de activación.";

            var usuario = await _userManager.FindByNameAsync(peticion.NombreUsuario!);
            if (usuario == null || usuario.EstaActivo)
            {

                return mensajeGenerico;
            }

            // Doc pág. 11: Impedir múltiples solicitudes en menos de 5 minutos
            string cacheKey = $"ReenvioActivacion_{usuario.Id}";
            if (_cache.TryGetValue(cacheKey, out _))
            {
                return mensajeGenerico;
            }

            var urlActivacion = await ObtenerUrlActivacionAsync(usuario, peticion.Origen!);
            Console.WriteLine($"[RESEND ACTIVATION LINK FOR {usuario.UserName}]: {urlActivacion}");
            var html = GenerarPlantillaCorreo(
                $"¡Hola, {usuario.Nombre}! 👋",
                "Has solicitado un nuevo enlace para activar tu cuenta en <strong style='color:#818cf8;'>LinkUpPro</strong>.",
                "Activar mi cuenta",
                urlActivacion,
                "Este enlace expira en 1 hora. Si no lo solicitaste, puedes ignorar este mensaje."
            );

            await _emailService.EnviarAsync(
                usuario.Email!,
                "Nuevo enlace de activación — LinkUpPro",
                html);

            // Guardar en cache por 5 minutos
            _cache.Set(cacheKey, true, TimeSpan.FromMinutes(5));

            return mensajeGenerico;
        }



        public async Task<string> OlvideContrasenaAsync(OlvideContrasenaRequest peticion)
        {

            const string mensajeGenerico = "Si el nombre de usuario corresponde a una cuenta registrada, recibirá un enlace para restablecer su contraseña.";

            var usuario = await _userManager.FindByNameAsync(peticion.NombreUsuario!);
            if (usuario == null)
            {
                return mensajeGenerico;
            }


            var urlReset = await ObtenerUrlResetContrasenaAsync(usuario, peticion.Origen!);
            Console.WriteLine($"[RESET PASSWORD LINK FOR {usuario.UserName}]: {urlReset}");
            var html = GenerarPlantillaCorreo(
                $"¡Hola, {usuario.Nombre}! 🔒",
                "Hemos recibido una solicitud para restablecer la contraseña de tu cuenta en <strong style='color:#818cf8;'>LinkUpPro</strong>.",
                "Restablecer contraseña",
                urlReset,
                "Este enlace expira en 1 hora. Si no solicitaste esto, ignora este mensaje."
            );

            await _emailService.EnviarAsync(
                usuario.Email!,
                "Restablecer contraseña — LinkUpPro",
                html);

            return mensajeGenerico;
        }



        public async Task<RestablecerContrasenaResponse> RestablecerContrasenaAsync(RestablecerContrasenaRequest peticion)
        {
            var respuesta = new RestablecerContrasenaResponse();

            var usuario = await _userManager.FindByIdAsync(peticion.UsuarioId!);
            if (usuario == null)
            {
                respuesta.TieneError = true;
                respuesta.Errores.Add("El enlace de restablecimiento no es válido.");
                return respuesta;
            }


            var tokenDecodificado = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(peticion.Token!));
            var resultado = await _userManager.ResetPasswordAsync(usuario, tokenDecodificado, peticion.NuevaContrasena!);

            if (!resultado.Succeeded)
            {
                respuesta.TieneError = true;
                if (resultado.Errors.Any(e => e.Code == "InvalidToken"))
                {
                    respuesta.Errores.Add("El enlace de restablecimiento es inválido o ha expirado.");
                }
                else
                {
                    respuesta.Errores.AddRange(resultado.Errors.Select(e => e.Description));
                }
                return respuesta;
            }


            await _userManager.ResetAccessFailedCountAsync(usuario);
            await _userManager.SetLockoutEndDateAsync(usuario, null);



            return respuesta;
        }



        public async Task<PerfilDto?> ObtenerPerfilAsync(string usuarioId)
        {
            var usuario = await _userManager.FindByIdAsync(usuarioId);
            if (usuario == null) return null;

            return new PerfilDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellidos = usuario.Apellidos,
                Telefono = usuario.PhoneNumber,
                Email = usuario.Email,
                NombreUsuario = usuario.UserName,
                FotoPerfilURL = usuario.FotoPerfilURL
            };
        }

        public async Task<ActualizarPerfilResponse> ActualizarPerfilAsync(ActualizarPerfilRequest peticion)
        {
            var respuesta = new ActualizarPerfilResponse();

            var usuario = await _userManager.FindByIdAsync(peticion.UsuarioId);
            if (usuario == null)
            {
                respuesta.TieneError = true;
                respuesta.Errores.Add("No posee permisos para modificar este perfil.");
                return respuesta;
            }


            bool quiereCambiarContrasena = !string.IsNullOrWhiteSpace(peticion.ContrasenaActual)
                                        || !string.IsNullOrWhiteSpace(peticion.NuevaContrasena)
                                        || !string.IsNullOrWhiteSpace(peticion.ConfirmacionNuevaContrasena);

            if (quiereCambiarContrasena)
            {
                bool faltan = string.IsNullOrWhiteSpace(peticion.ContrasenaActual)
                           || string.IsNullOrWhiteSpace(peticion.NuevaContrasena)
                           || string.IsNullOrWhiteSpace(peticion.ConfirmacionNuevaContrasena);

                if (faltan)
                {
                    respuesta.TieneError = true;
                    respuesta.Errores.Add("Para cambiar su contraseña debe completar la contraseña actual, la nueva contraseña y su confirmación.");
                    return respuesta;
                }


                if (peticion.NuevaContrasena != peticion.ConfirmacionNuevaContrasena)
                {
                    respuesta.TieneError = true;
                    respuesta.Errores.Add("La nueva contraseña y su confirmación no coinciden.");
                    return respuesta;
                }


                var esIgual = await _userManager.CheckPasswordAsync(usuario, peticion.NuevaContrasena!);
                if (esIgual)
                {
                    respuesta.TieneError = true;
                    respuesta.Errores.Add("La nueva contraseña debe ser diferente de la contraseña actual.");
                    return respuesta;
                }


                var resultadoCambio = await _userManager.ChangePasswordAsync(
                    usuario,
                    peticion.ContrasenaActual!,
                    peticion.NuevaContrasena!);

                if (!resultadoCambio.Succeeded)
                {
                    respuesta.TieneError = true;

                    var esActualIncorrecta = resultadoCambio.Errors
                        .Any(e => e.Code == "PasswordMismatch");

                    if (esActualIncorrecta)
                        respuesta.Errores.Add("La contraseña actual es incorrecta.");
                    else
                        respuesta.Errores.AddRange(resultadoCambio.Errors.Select(e => e.Description));

                    return respuesta;
                }

                respuesta.SeActualizoContrasena = true;
            }


            usuario.Nombre = peticion.Nombre.Trim();
            usuario.Apellidos = peticion.Apellidos.Trim();
            usuario.PhoneNumber = peticion.Telefono.Trim();


            string? fotoAnteriorAEliminar = null;
            if (peticion.NuevaFotoUrl != null)
            {
                fotoAnteriorAEliminar = peticion.FotoAnteriorUrl;
                usuario.FotoPerfilURL = peticion.NuevaFotoUrl;
            }


            var resultadoUpdate = await _userManager.UpdateAsync(usuario);
            if (!resultadoUpdate.Succeeded)
            {
                respuesta.TieneError = true;
                respuesta.Errores.AddRange(resultadoUpdate.Errors.Select(e => e.Description));
                return respuesta;
            }


            if (fotoAnteriorAEliminar != null)
            {
                try
                {
                    var rutaFisica = Path.Combine(
                        Directory.GetCurrentDirectory(), "wwwroot",
                        fotoAnteriorAEliminar.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                    if (File.Exists(rutaFisica))
                        File.Delete(rutaFisica);
                }
                catch
                {

                }
            }
            if (respuesta.SeActualizoContrasena)
            {
                await _userManager.UpdateSecurityStampAsync(usuario);
                await _signInManager.SignOutAsync();
            }
            else
            {
                await _signInManager.RefreshSignInAsync(usuario);
            }
            return respuesta;
        }



        private async Task<string> ObtenerUrlActivacionAsync(AppUser usuario, string origen)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(usuario);
            var tokenCodificado = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            return QueryHelpers.AddQueryString(
                $"{origen}/Cuenta/ConfirmarCuenta",
                new Dictionary<string, string?>
                {
                    { "usuarioId", usuario.Id },
                    { "token", tokenCodificado }
                });
        }

        private async Task<string> ObtenerUrlResetContrasenaAsync(AppUser usuario, string origen)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            var tokenCodificado = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            return QueryHelpers.AddQueryString(
                $"{origen}/Cuenta/RestablecerContrasena",
                new Dictionary<string, string?>
                {
                    { "usuarioId", usuario.Id },
                    { "token", tokenCodificado }
                });
        }

        private string GenerarPlantillaCorreo(string saludo, string mensaje, string textoBoton, string urlAccion, string notaExpiracion)
        {
            return $@"<!DOCTYPE html>
<html lang='es'>
<head>
  <meta charset='UTF-8'>
  <meta name='color-scheme' content='light dark'>
  <meta name='supported-color-schemes' content='light dark'>
  <style>
    :root {{
      color-scheme: light dark;
      supported-color-schemes: light dark;
    }}
    @media (prefers-color-scheme: dark) {{
      .email-card {{ background-color: #1e1e2d !important; border-color: rgba(99,102,241,0.2) !important; box-shadow: 0 8px 32px rgba(0,0,0,0.4) !important; }}
      .text-main {{ color: #f8fafc !important; }}
      .text-muted {{ color: #cbd5e1 !important; }}
      .text-sub {{ color: #64748b !important; }}
      .email-divider {{ border-top-color: #334155 !important; }}
      .note-box {{ background-color: rgba(245,158,11,0.1) !important; border-left-color: #f59e0b !important; }}
      .note-text {{ color: #fcd34d !important; }}
    }}
  </style>
</head>
<body style='margin:0;padding:0;background-color:transparent;font-family:""Inter"",Segoe UI,Roboto,Helvetica Neue,Arial,sans-serif;'>
  <table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='background-color:transparent;padding:40px 0;'>
    <tr>
      <td align='center'>
        <table class='email-card' role='presentation' width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff;border-radius:16px;overflow:hidden;box-shadow:0 4px 24px rgba(0,0,0,0.08); border: 1px solid #e5e7eb;'>
          <!-- Header -->
          <tr>
            <td style='background:linear-gradient(135deg,#6366f1,#8b5cf6);padding:40px 40px 32px 40px;text-align:center;'>
              <h1 style='margin:0;font-size:32px;font-weight:800;color:#ffffff;letter-spacing:-0.5px;text-shadow: 0 2px 4px rgba(0,0,0,0.2);'>LinkUpPro</h1>
              <p style='margin:8px 0 0 0;font-size:15px;color:rgba(255,255,255,0.9);font-weight:500;'>Tu red profesional, tu futuro</p>
            </td>
          </tr>
          <!-- Body -->
          <tr>
            <td style='padding:40px 40px 16px 40px;'>
              <h2 class='text-main' style='margin:0 0 8px 0;font-size:24px;font-weight:700;color:#1f2937;'>{saludo}</h2>
              <p class='text-muted' style='margin:0 0 24px 0;font-size:16px;color:#4b5563;line-height:1.6;'>
                {mensaje}
              </p>
              
              <!-- CTA Button -->
              <table role='presentation' cellpadding='0' cellspacing='0' style='margin:0 auto 32px auto;'>
                <tr>
                  <td align='center' style='border-radius:12px;background:linear-gradient(135deg,#6366f1,#8b5cf6);box-shadow: 0 4px 15px rgba(99,102,241,0.4);'>
                    <a href='{urlAccion}' target='_blank' style='display:inline-block;padding:16px 48px;font-size:16px;font-weight:700;color:#ffffff;text-decoration:none;border-radius:12px;text-transform:uppercase;letter-spacing:1px;'>
                      {textoBoton}
                    </a>
                  </td>
                </tr>
              </table>
              <!-- Expiration notice -->
              <table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-bottom:24px;'>
                <tr>
                  <td class='note-box' style='background-color:#fef3c7;border-left:4px solid #f59e0b;border-radius:8px;padding:14px 18px;'>
                    <p class='note-text' style='margin:0;font-size:14px;color:#92400e;line-height:1.5;'>
                      <strong>Nota:</strong> {notaExpiracion}
                    </p>
                  </td>
                </tr>
              </table>
              <!-- Fallback link -->
              <p class='text-sub' style='margin:0 0 8px 0;font-size:13px;color:#9ca3af;line-height:1.5;'>
                Si el botón no funciona, copia y pega el siguiente enlace en tu navegador:
              </p>
              <p style='margin:0;font-size:13px;color:#818cf8;word-break:break-all;line-height:1.5;'>
                {urlAccion}
              </p>
            </td>
          </tr>
          <!-- Divider -->
          <tr>
            <td style='padding:0 40px;'>
              <hr class='email-divider' style='border:none;border-top:1px solid #e5e7eb;margin:0;'>
            </td>
          </tr>
          <!-- Footer -->
          <tr>
            <td style='padding:24px 40px 32px 40px;text-align:center;'>
              <p class='text-sub' style='margin:0 0 6px 0;font-size:13px;color:#9ca3af;line-height:1.5;'>
                Este correo fue enviado por <strong class='text-muted' style='color:#6b7280;'>LinkUpPro</strong> de forma automática.
              </p>
              <p class='text-sub' style='margin:0;font-size:12px;color:#9ca3af;'>
                &copy; {DateTime.Now.Year} LinkUpPro. Todos los derechos reservados.
              </p>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
        }
    }
}