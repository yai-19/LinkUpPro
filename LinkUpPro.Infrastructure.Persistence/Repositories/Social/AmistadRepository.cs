using LinkUpPro.Core.Domain.Common.Enums.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class AmistadRepository : GenericRepository<Amistad>, IAmistadRepository
    {
        public AmistadRepository(LinkUpProDbContext dbContext) : base(dbContext) { }

        public async Task<Amistad?> GetAmistadActivaAsync(string usuarioUnoId, string usuarioDosId)
        {
            return await _dbContext.Set<Amistad>()
                .FirstOrDefaultAsync(a =>
                    a.Estado == EstadoAmistad.Activa &&  
                    ((a.UsuarioUnoId == usuarioUnoId && a.UsuarioDosId == usuarioDosId) ||
                     (a.UsuarioUnoId == usuarioDosId && a.UsuarioDosId == usuarioUnoId)));
        }
    }
}