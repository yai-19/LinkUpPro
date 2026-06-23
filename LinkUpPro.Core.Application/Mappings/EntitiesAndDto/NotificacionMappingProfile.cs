using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using AutoMapper;

namespace LinkUpPro.Core.Application.Mappings.EntitiesAndDto
{
    public class NotificacionMappingProfile : Profile
    {
        public NotificacionMappingProfile()
        {
            CreateMap<Notificacion, NotificacionDto>()
                .ReverseMap()
                .ForMember(dest => dest.Publicacion, opt => opt.Ignore())
                .ForMember(dest => dest.Comentario, opt => opt.Ignore())
                .ForMember(dest => dest.Respuesta, opt => opt.Ignore());
        }
    }
}
