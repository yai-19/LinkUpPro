using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Application.Mappings
{
    public class ComentarioMappingProfile : Profile
    {
        public ComentarioMappingProfile()
        {
            CreateMap<Comentario, ComentarioDto>()
                .ReverseMap()
                .ForMember(dest => dest.Publicacion, opt => opt.Ignore())
                .ForMember(dest => dest.Respuestas, opt => opt.Ignore())
                .ForMember(dest => dest.Notificaciones, opt => opt.Ignore());
        }
    }
}
