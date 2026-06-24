using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IReaccionRepository : IGenericRepository<Reaccion>
    {
        Task<Reaccion?> GetByUsuarioYPublicacionAsync(string usuarioId, int publicacionId);
    }
}