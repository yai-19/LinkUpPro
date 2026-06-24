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
        private readonly IAmistadRepository _amistadRepository;
        private readonly IMapper _mapper;
        public AmistadService(
            IAmistadRepository repository,
            IMapper mapper) : base(repository, mapper)
        {
            _amistadRepository = repository;
            _mapper = mapper;
        }

        public async Task<List<string>> ObtenerIdsAmigosActivosAsync(string usuarioId)
        {
            var friendships = await _amistadRepository.FindAsync(a =>
                a.Estado == EstadoAmistad.Activa &&
                (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId));

            return friendships
                .Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToList();
        }

        public async Task<List<string>> CalcularAmigosEnComunAsync(string usuarioId1, string usuarioId2)
        {
            var amigosUsuario1 = await ObtenerIdsAmigosActivosAsync(usuarioId1);
            var amigosUsuario2 = await ObtenerIdsAmigosActivosAsync(usuarioId2);
            return amigosUsuario1.Intersect(amigosUsuario2).ToList();
        }

        public async Task<bool> ExisteAmistadActivaAsync(string usuarioId1, string usuarioId2)
        {
            var amistad = await _amistadRepository.GetAmistadActivaAsync(usuarioId1, usuarioId2);
            return amistad != null;
        }
        
        public async Task<AmistadDto?> ObtenerAmistadAsync(string usuarioId1, string usuarioId2)
        {
            var entidad = await _amistadRepository.GetAmistadActivaAsync(usuarioId1, usuarioId2);
            return entidad == null ? null : _mapper.Map<AmistadDto>(entidad);
        }
    }
}