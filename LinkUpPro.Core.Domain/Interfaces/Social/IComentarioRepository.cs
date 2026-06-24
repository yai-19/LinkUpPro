using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IComentarioRepository : IGenericRepository<Comentario>
    {
        Task<Comentario?> GetByIdWithRespuestasAsync(int id);
        Task<List<Comentario>> GetByPublicacionIdAsync(int publicacionId);
    }
}