using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Application.ViewModels.Battleship;

namespace LinkUpPro.Core.Application.Mappings.DtosAndViewModels
{
    public class BattleshipDtoMappingProfile : Profile
    {
        public BattleshipDtoMappingProfile()
        {
            CreateMap<TableroDto, TableroViewModel>();
            CreateMap<CeldaTableroDto, CeldaViewModel>();
        }
    }
}
