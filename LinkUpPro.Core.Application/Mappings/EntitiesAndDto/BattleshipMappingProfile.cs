using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Application.Mappings.EntitiesAndDto
{
    public class BattleshipMappingProfile : Profile
    {
        public BattleshipMappingProfile()
        {
            CreateMap<Partida, PartidaDto>()
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
                .ForMember(dest => dest.DuracionEnHoras, opt => opt.Ignore())
                .ForMember(dest => dest.Jugador1, opt => opt.Ignore())
                .ForMember(dest => dest.Jugador2, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Estado, opt => opt.Ignore())
                .ForMember(dest => dest.Barcos, opt => opt.Ignore())
                .ForMember(dest => dest.Ataques, opt => opt.Ignore());

            CreateMap<Barco, BarcoDto>()
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo.ToString()))
                .ReverseMap()
                .ForMember(dest => dest.Tipo, opt => opt.Ignore())
                .ForMember(dest => dest.Posiciones, opt => opt.Ignore());

            CreateMap<Ataque, AtaqueDto>()
                .ForMember(dest => dest.Resultado, opt => opt.MapFrom(src => src.Resultado.ToString()))
                .ReverseMap()
                .ForMember(dest => dest.Resultado, opt => opt.Ignore());
        }
    }
}