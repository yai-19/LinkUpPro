using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using AutoMapper;

namespace LinkUpPro.Core.Application.Mappings.DtosAndViewModels
{
    public class RespuestaDtoMappingProfile : Profile
    {
        public RespuestaDtoMappingProfile()
        {
            CreateMap<RespuestaDto, RespuestaViewModel>()
                .ReverseMap();
        }
    }
}
