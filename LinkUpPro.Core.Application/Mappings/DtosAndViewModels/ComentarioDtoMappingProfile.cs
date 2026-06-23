using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using AutoMapper;


namespace LinkUpPro.Core.Application.Mappings.EntitiesAndDto
{
    public class ComentarioDtoMappingProfile: Profile 
    {
        public ComentarioDtoMappingProfile()
        {

            CreateMap<ComentarioDto, ComentarioViewModel>()
                .ReverseMap();
        }
    }
}
