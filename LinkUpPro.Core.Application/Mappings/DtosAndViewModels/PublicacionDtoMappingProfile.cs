using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Application.Dtos.Social;
using AutoMapper;

namespace LinkUpPro.Core.Application.Mappings.DtosAndViewModels
{
    public class PublicacionDtoMappingProfile: Profile
    {
        public PublicacionDtoMappingProfile()
        {
            CreateMap<PublicacionDto, PublicacionViewModel>()
                .ForMember(dest => dest.ImagenArchivo, opt => opt.Ignore())
                .ForMember(dest => dest.RutaImagenActual, opt => opt.MapFrom(src => src.RutaImagen))
                .ReverseMap()
                .ForMember(dest => dest.RutaImagen, opt => opt.MapFrom(src => src.RutaImagenActual));
        }
    }
}
