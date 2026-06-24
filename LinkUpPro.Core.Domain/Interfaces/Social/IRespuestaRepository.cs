using LinkUpPro.Core.Domain.Entities.Social;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IRespuestaRepository : IGenericRepository<Respuesta>
    {
        Task<Respuesta?> GetByIdWithSubRespuestasAsync(int id);
    }
}