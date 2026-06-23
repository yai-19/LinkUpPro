using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using AutoMapper;

namespace LinkUpPro.Core.Application.Mappings.EntitiesAndDto
{
    public class AmistadMappingProfile: Profile
    { 
        public AmistadMappingProfile()
        {
            CreateMap<Amistad, AmistadDto>()
                 .ReverseMap();
        }   
    }
}
