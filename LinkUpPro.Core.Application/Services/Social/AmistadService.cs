using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class AmistadService : GenericService<Amistad, AmistadDto>, IAmistadService
    {
        private readonly IGenericRepository<Amistad> _amistadRepository;

        public AmistadService(IGenericRepository<Amistad> repository, IMapper mapper) : base(repository, mapper)
        {
            _amistadRepository = repository;
        }

        public async Task<List<string>> ObtenerIdsAmigosActivosAsync(string usuarioId)
        {
            var friendships = await _amistadRepository.FindAsync(a => a.Estado == EstadoAmistad.Activa &&
                (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId));

            return friendships
                .Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToList();
        }

        public async Task<List<string>> CalcularAmigosEnComunAsync(string usuarioId1, string usuarioId2)
        {
            // 1. Obtener amigos del primer usuario usando LINQ
            var amigosUsuario1 = await ObtenerIdsAmigosActivosAsync(usuarioId1);

            // 2. Obtener amigos del segundo usuario usando LINQ
            var amigosUsuario2 = await ObtenerIdsAmigosActivosAsync(usuarioId2);

            // 3. Intersección dinámica rigurosa con LINQ (.Intersect)
            var idsEnComun = amigosUsuario1.Intersect(amigosUsuario2).ToList();

            return idsEnComun;
        }
    }
}