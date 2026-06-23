using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Domain.Entities.Social;

namespace LinkUpPro.Core.Application.Mappings.EntitiesAndDto
{
    public class PublicacionMappingProfile : Profile
    {
        public PublicacionMappingProfile()
        {
            CreateMap<Publicacion, PublicacionDto>()
                .ReverseMap()
                .ForMember(dest => dest.Comentarios, opt => opt.Ignore())
                .ForMember(dest => dest.Reacciones, opt => opt.Ignore())
                .ForMember(dest => dest.Notificaciones, opt => opt.Ignore());
        }
    }
}
