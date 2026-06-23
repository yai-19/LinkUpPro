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
        private readonly IGenericRepository<Notificacion> _notificacionRepository;

        public NotificacionService(IGenericRepository<Notificacion> repository, IMapper mapper) : base(repository, mapper)
        {
            _notificacionRepository = repository;
           
        }

        public async Task EnviarNotificacionAsync(string origenId, string destinoId, TipoNotificacion tipo, string descripcion, int? publicacionId = null)
        {
            // Evitar auto-notificaciones 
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
            var entidades = await _notificacionRepository.FindAsync(n => n.UsuarioDestinoId == usuarioDestinoId);
            var ordenadas = entidades.OrderByDescending(n => n.FechaCreacion).ToList();
            return _mapper.Map<List<NotificacionDto>>(ordenadas);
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
    }
}
