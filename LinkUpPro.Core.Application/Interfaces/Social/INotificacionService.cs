using LinkUpPro.Application.Interfaces;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Application.Interfaces.Social
{
    public interface INotificacionService : IGenericService<NotificacionDto>
    {
        Task EnviarNotificacionAsync(string origenId, string destinoId, TipoNotificacion tipo, string descripcion, int? publicacionId = null);
        Task<List<NotificacionDto>> ObtenerMisNotificacionesAsync(string usuarioDestinoId);
        Task MarcarComoLeidaAsync(int notificacionId);
        Task<int> ContarNoLeidasAsync(string usuarioDestinoId);
        Task MarcarTodasComoLeidasAsync(string usuarioDestinoId);
    }
}
