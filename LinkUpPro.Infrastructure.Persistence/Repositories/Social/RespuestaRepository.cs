using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class RespuestaRepository : GenericRepository<Respuesta>, IRespuestaRepository
    {
        public RespuestaRepository(LinkUpProDbContext dbContext) : base(dbContext) { }

        public async Task<Respuesta?> GetByIdWithSubRespuestasAsync(int id)
        {
            return await _dbContext.Set<Respuesta>()
                .Include(r => r.Respuestas.Where(sub => !sub.EstaEliminada))
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}