using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class AmistadService : GenericService<Amistad, AmistadDto>, IAmistadService
    {
        private readonly IAmistadRepository _amistadRepository;
        private readonly IMapper _mapper;
        private readonly IUsuarioService _usuarioService;

        public AmistadService(
            IAmistadRepository repository,
            IUsuarioService usuario,
            IMapper mapper) : base(repository, mapper)
        {
            _amistadRepository = repository;
            _usuarioService = usuario;
            _mapper = mapper;
        }

        public async Task<List<string>> ObtenerIdsAmigosActivosAsync(string usuarioId)
        {
            var friendships = await _amistadRepository.FindAsync(a =>
                a.Estado == EstadoAmistad.Activa &&
                (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId));

            return friendships
                .Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToList();
        }

        public async Task<List<string>> CalcularAmigosEnComunAsync(string usuarioId1, string usuarioId2)
        {
            var amigosUsuario1 = await ObtenerIdsAmigosActivosAsync(usuarioId1);
            var amigosUsuario2 = await ObtenerIdsAmigosActivosAsync(usuarioId2);
            return amigosUsuario1.Intersect(amigosUsuario2).ToList();
        }

        public async Task<bool> ExisteAmistadActivaAsync(string usuarioId1, string usuarioId2)
        {
            var amistad = await _amistadRepository.GetAmistadActivaAsync(usuarioId1, usuarioId2);
            return amistad != null;
        }
        
        public async Task<AmistadDto?> ObtenerAmistadAsync(string usuarioId1, string usuarioId2)
        {
            var entidad = await _amistadRepository.GetAmistadActivaAsync(usuarioId1, usuarioId2);
            return entidad == null ? null : _mapper.Map<AmistadDto>(entidad);
        }

        public async Task<List<AmigoResumenDto>> ObtenerAmigosConDatosAsync(string usuarioId, string? busqueda = null)
        {
            var amistades = await _amistadRepository.FindAsync(a =>
                a.Estado == EstadoAmistad.Activa &&
                (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId));

            var amigosIds = amistades
                .Select(a => new
                {
                    AmigoId = a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId,
                    a.Id,
                    a.FechaCreacion
                })
                .ToList();

            var idsParaBuscar = amigosIds.Select(x => x.AmigoId);
            var usuarios = await _usuarioService.ObtenerResumenesAsync(idsParaBuscar);

            var resultado = amigosIds
                .Where(x => usuarios.ContainsKey(x.AmigoId))
                .Select(x => new AmigoResumenDto
                {
                    UsuarioId = x.AmigoId,
                    NombreCompleto = usuarios[x.AmigoId].Nombre,
                    NombreUsuario = usuarios[x.AmigoId].Username,
                    FotoPerfilUrl = usuarios[x.AmigoId].Foto,
                    AmistadId = x.Id,
                    FechaAmistad = x.FechaCreacion
                })
                .OrderBy(a => a.NombreCompleto)
                .ToList();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var b = busqueda.Trim();
                resultado = resultado
                    .Where(a =>
                        a.NombreCompleto.Contains(b, StringComparison.OrdinalIgnoreCase) ||
                        a.NombreUsuario.Contains(b, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return resultado; 
        }
    }
}