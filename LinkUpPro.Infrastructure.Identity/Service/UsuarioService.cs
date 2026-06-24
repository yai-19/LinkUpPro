using LinkUpPro.Core.Application.Dtos.Cuenta;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Identity.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<AppUser> _userManager;

        public UsuarioService(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<UsuarioBasicoDto>> ObtenerUsuariosActivosAsync()
        {
            var usuarios = await _userManager.Users.Where(u => u.EstaActivo).ToListAsync();
            return usuarios.Select(u => new UsuarioBasicoDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Apellidos = u.Apellidos,
                Username = u.UserName ?? "",
                Foto = u.FotoPerfilURL ?? "",
                EstaActivo = u.EstaActivo
            }).ToList();
        }

        public async Task<UsuarioBasicoDto?> ObtenerUsuarioPorIdAsync(string id)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u == null) return null;

            return new UsuarioBasicoDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Apellidos = u.Apellidos,
                Username = u.UserName ?? "",
                Foto = u.FotoPerfilURL ?? "",
                EstaActivo = u.EstaActivo
            };
        }
        public async Task<UsuarioBasicoDto?> ObtenerResumenAsync(string usuarioId)
        {
            var user = await _userManager.FindByIdAsync(usuarioId);
            if (user == null) return null;

            return new UsuarioBasicoDto
            {
                Id = user.Id,
                Nombre = $"{user.Nombre} {user.Apellidos}",
                Username = user.UserName!,
                Foto = user.FotoPerfilURL!  
            };
        }

        public async Task<Dictionary<string, UsuarioBasicoDto>> ObtenerResumenesAsync(IEnumerable<string> usuarioIds)
        {
            var ids = usuarioIds.Distinct().ToList();
            var resultado = new Dictionary<string, UsuarioBasicoDto>();

            foreach (var id in ids)
            {
                var resumen = await ObtenerResumenAsync(id);
                if (resumen != null)
                    resultado[id] = resumen;
            }

            return resultado;
        }
    }
}
