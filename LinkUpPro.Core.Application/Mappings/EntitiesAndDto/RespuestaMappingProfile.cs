using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using AutoMapper;

namespace LinkUpPro.Core.Application.Mappings.EntitiesAndDto
{
    public class RespuestaMappingProfile : Profile
    {
        public RespuestaMappingProfile()
        {
            // Entity <-> DTO
            CreateMap<Respuesta, RespuestaDto>()
                .ReverseMap()
                .ForMember(dest => dest.Comentario, opt => opt.Ignore())
                .ForMember(dest => dest.RespuestaPadre, opt => opt.Ignore())
                .ForMember(dest => dest.Respuestas, opt => opt.Ignore())
                .ForMember(dest => dest.Notificaciones, opt => opt.Ignore());
        }
    }
}
