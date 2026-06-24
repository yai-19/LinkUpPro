using LinkUpPro.Application.Interfaces;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.ViewModels.Social;

namespace LinkUpPro.Core.Application.Interfaces.Social
{
    public interface IComentarioService : IGenericService<ComentarioDto>
    {
        Task<ComentarioDto?> CrearComentarioAsync(ComentarioViewModel model, string usuarioId);
        Task<ComentarioDto?> EditarComentarioAsync(int id, ComentarioViewModel model, string usuarioId);
        Task<bool> EliminarComentarioAsync(int id, string usuarioId);
        Task<List<ComentarioDto>> ObtenerPorPublicacionAsync(int publicacionId);
    }
}