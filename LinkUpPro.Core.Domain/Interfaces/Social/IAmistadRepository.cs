using LinkUpPro.Core.Domain.Entities.Social;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IAmistadRepository : IGenericRepository<Amistad>
    {
        Task<Amistad?> GetAmistadActivaAsync(string usuarioUnoId, string usuarioDosId);
    }
}