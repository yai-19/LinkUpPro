using LinkUpPro.Core.Domain.Entities.Social;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface INotificacionRepository : IGenericRepository<Notificacion>
    {
        Task<List<Notificacion>> GetByDestinoOrdenadoAsync(string usuarioDestinoId);
        Task<int> ContarNoLeidasAsync(string usuarioDestinoId);
    }
}