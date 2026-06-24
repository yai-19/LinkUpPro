using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class NotificacionService : GenericService<Notificacion, NotificacionDto>, INotificacionService
    {
        private readonly INotificacionRepository _notificacionRepository;
        private readonly IMapper _mapper;
        public NotificacionService(
            INotificacionRepository repository,
            IMapper mapper) : base(repository, mapper)
        {
            _notificacionRepository = repository;
            _mapper = mapper;
            
        }

        public async Task EnviarNotificacionAsync(string origenId, string destinoId,
            TipoNotificacion tipo, string descripcion, int? publicacionId = null)
        {
            if (origenId == destinoId) return;

            var notificacionDto = new NotificacionDto
            {
                UsuarioOrigenId = origenId,
                UsuarioDestinoId = destinoId,
                TipoNotificacion = tipo,
                Descripcion = descripcion,
                PublicacionId = publicacionId,
                EstaLeida = false,
                FechaCreacion = DateTime.Now
            };

            await AddAsync(notificacionDto);
        }

        public async Task<List<NotificacionDto>> ObtenerMisNotificacionesAsync(string usuarioDestinoId)
        {
            var entidades = await _notificacionRepository.GetByDestinoOrdenadoAsync(usuarioDestinoId);
            return _mapper.Map<List<NotificacionDto>>(entidades);
        }

        public async Task MarcarComoLeidaAsync(int notificacionId)
        {
            var notificacion = await _notificacionRepository.GetByIdAsync(notificacionId);
            if (notificacion != null)
            {
                notificacion.EstaLeida = true;
                await _notificacionRepository.UpdateAsync(notificacion);
            }
        }

        public async Task<int> ContarNoLeidasAsync(string usuarioDestinoId)
        {
            return await _notificacionRepository.ContarNoLeidasAsync(usuarioDestinoId);
        }

        public async Task MarcarTodasComoLeidasAsync(string usuarioDestinoId)
        {
            var noLeidas = await _notificacionRepository.FindAsync(n =>
                n.UsuarioDestinoId == usuarioDestinoId && !n.EstaLeida);

            foreach (var notificacion in noLeidas)
            {
                notificacion.EstaLeida = true;
                await _notificacionRepository.UpdateAsync(notificacion);
            }
        }
    }
}
