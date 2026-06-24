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
    }
}
