using LinkUpPro.Core.Application.Dtos.Cuenta;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<List<UsuarioBasicoDto>> ObtenerUsuariosActivosAsync();
        Task<UsuarioBasicoDto?> ObtenerUsuarioPorIdAsync(string id);
        Task<UsuarioBasicoDto?> ObtenerResumenAsync(string usuarioId);
        Task<Dictionary<string, UsuarioBasicoDto>> ObtenerResumenesAsync(IEnumerable<string> usuarioIds);
    }
}
