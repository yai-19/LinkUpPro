using LinkUpPro.Application.Interfaces;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.ViewModels.Social;

namespace LinkUpPro.Core.Application.Interfaces.Social
{
    public interface IPublicacionService : IGenericService<PublicacionDto>
    {
        Task<List<PublicacionFeedDto>> ObtenerFeedDetalladoAsync(string usuarioAutenticadoId, FeedFiltroViewModel filtros);
        Task<PublicacionDto?> CrearConMediosAsync(PublicacionViewModel model, string usuarioId);
        Task<PublicacionDto?> EditarConMediosAsync(int id, PublicacionViewModel model, string usuarioId);
        Task<bool> EliminarPublicacionAsync(int id, string usuarioId);
    }
}
