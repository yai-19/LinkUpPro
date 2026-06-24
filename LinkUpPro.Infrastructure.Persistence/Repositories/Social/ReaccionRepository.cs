using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class ReaccionRepository : GenericRepository<Reaccion>, IReaccionRepository
    {
        public ReaccionRepository(LinkUpProDbContext dbContext) : base(dbContext) { }

        public async Task<Reaccion?> GetByUsuarioYPublicacionAsync(string usuarioId, int publicacionId)
        {
            return await _dbContext.Set<Reaccion>()
                .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.PublicacionId == publicacionId);
        }
    }
}