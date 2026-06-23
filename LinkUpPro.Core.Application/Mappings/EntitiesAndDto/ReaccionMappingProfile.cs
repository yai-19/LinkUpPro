using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Domain.Entities;
using AutoMapper;

namespace LinkUpPro.Core.Application.Mappings.EntitiesAndDto
{
    public class ReaccionMappingProfile : Profile
    { 
        public ReaccionMappingProfile()
        {
            CreateMap<Reaccion, ReaccionDto>()
                .ReverseMap()
                .ForMember(dest => dest.Publicacion, opt => opt.Ignore());
        }
    }
}
