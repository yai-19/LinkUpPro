using LinkUpPro.Core.Domain.Entities.Social;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IPublicacionRepository : IGenericRepository<Publicacion>
    {
        Task<Publicacion?> GetByIdWithIncludesAsync(int id);
        Task<List<Publicacion>> GetFeedAsync(List<string> amigosIds);
        Task<List<Publicacion>> GetFeedAsync(List<string> amigosIds, string usuarioAutenticadoId);
    }
}