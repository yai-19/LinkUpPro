using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class ReaccionService : GenericService<Reaccion, ReaccionDto>, IReaccionService
    {
        private readonly IReaccionRepository _reaccionRepository;
        private readonly IMapper _mapper;

        public ReaccionService(
            IReaccionRepository repository,
            IMapper mapper) : base(repository, mapper)
        {
            _reaccionRepository = repository;
            _mapper = mapper;
        }

        public async Task<ReaccionDto?> RegistrarOActualizarAsync(ReaccionViewModel model, string usuarioId)
        {
            var existente = await _reaccionRepository.GetByUsuarioYPublicacionAsync(usuarioId, model.PublicacionId);

            if (existente != null)
            {
                if (existente.TipoReaccion == model.TipoReaccion)
                {
                    await _reaccionRepository.DeleteAsync(existente);
                    return null;
                }
                existente.TipoReaccion = model.TipoReaccion;
                await _reaccionRepository.UpdateAsync(existente);
                return _mapper.Map<ReaccionDto>(existente);
            }

            var nueva = new Reaccion
            {
                TipoReaccion = model.TipoReaccion,
                PublicacionId = model.PublicacionId,
                Publicacion = null!,
                UsuarioId = usuarioId
            };

            var resultado = await _reaccionRepository.AddAsync(nueva);
            return _mapper.Map<ReaccionDto>(resultado);
        }

        public async Task<bool> EliminarReaccionAsync(int publicacionId, string usuarioId)
        {
            var entidad = await _reaccionRepository.GetByUsuarioYPublicacionAsync(usuarioId, publicacionId);
            if (entidad == null) return false;

            await _reaccionRepository.DeleteAsync(entidad);
            return true;
        }

        public async Task<ReaccionDto?> ObtenerReaccionUsuarioAsync(int publicacionId, string usuarioId)
        {
            var entidad = await _reaccionRepository.GetByUsuarioYPublicacionAsync(usuarioId, publicacionId);
            return entidad == null ? null : _mapper.Map<ReaccionDto>(entidad);
        }
    }
}