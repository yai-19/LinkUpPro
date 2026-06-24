using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class AmistadRepository : GenericRepository<Amistad>, IAmistadRepository
    {
        public AmistadRepository(LinkUpProDbContext dbContext) : base(dbContext)
        {
        }
    }
}
