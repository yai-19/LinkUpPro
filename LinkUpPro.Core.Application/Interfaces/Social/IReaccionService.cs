using LinkUpPro.Application.Interfaces;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.ViewModels.Social;

namespace LinkUpPro.Core.Application.Interfaces.Social
{
    public interface IReaccionService : IGenericService<ReaccionDto>
    {
        Task<ReaccionDto?> RegistrarOActualizarAsync(ReaccionViewModel model, string usuarioId);
        Task<bool> EliminarReaccionAsync(int publicacionId, string usuarioId);
        Task<ReaccionDto?> ObtenerReaccionUsuarioAsync(int publicacionId, string usuarioId);
    }
}