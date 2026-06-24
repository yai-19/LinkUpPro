using LinkUpPro.Application.Interfaces;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.ViewModels.Social;

namespace LinkUpPro.Core.Application.Interfaces.Social
{
    public interface IRespuestaService : IGenericService<RespuestaDto>
    {
        Task<RespuestaDto?> CrearRespuestaAsync(RespuestaViewModel model, string usuarioId);
        Task<RespuestaDto?> EditarRespuestaAsync(int id, RespuestaViewModel model, string usuarioId);
        Task<bool> EliminarRespuestaAsync(int id, string usuarioId);
    }
}