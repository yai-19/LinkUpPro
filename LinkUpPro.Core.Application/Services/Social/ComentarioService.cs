using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class ComentarioService : GenericService<Comentario, ComentarioDto>, IComentarioService
    {
        private readonly IComentarioRepository _comentarioRepository;
        private readonly IGenericRepository<Publicacion> _publicacionRepository;
        private readonly IMapper _mapper;

        public ComentarioService(
            IComentarioRepository repository,
            IGenericRepository<Publicacion> publicacionRepository,
            IMapper mapper) : base(repository, mapper)
        {
            _comentarioRepository = repository;
            _publicacionRepository = publicacionRepository;
            _mapper = mapper;
        }

        public async Task<ComentarioDto?> CrearComentarioAsync(ComentarioViewModel model, string usuarioId)
        {
            var publicacion = await _publicacionRepository.GetByIdAsync(model.PublicacionId);
            if (publicacion == null || publicacion.EstaEliminada || !publicacion.PermiteComentarios)
                return null;

            var entidad = new Comentario
            {
                Contenido = model.Contenido.Trim(),
                PublicacionId = model.PublicacionId,
                Publicacion = publicacion,
                UsuarioId = usuarioId,
                FechaCreacion = DateTime.Now,
                EstaEditado = false,
                EstaEliminado = false
            };

            var resultado = await _comentarioRepository.AddAsync(entidad);
            return _mapper.Map<ComentarioDto>(resultado);
        }

        public async Task<ComentarioDto?> EditarComentarioAsync(int id, ComentarioViewModel model, string usuarioId)
        {
            var entidad = await _comentarioRepository.GetByIdAsync(id);
            if (entidad == null || entidad.UsuarioId != usuarioId) return null;

            entidad.Contenido = model.Contenido.Trim();
            entidad.EstaEditado = true;
            entidad.FechaEdicion = DateTime.Now;

            await _comentarioRepository.UpdateAsync(entidad);
            return _mapper.Map<ComentarioDto>(entidad);
        }

        public async Task<bool> EliminarComentarioAsync(int id, string usuarioId)
        {
            var entidad = await _comentarioRepository.GetByIdWithRespuestasAsync(id);
            if (entidad == null || entidad.UsuarioId != usuarioId) return false;

            // Si tiene respuestas, eliminación lógica conservando hilo
            if (entidad.Respuestas.Any(r => !r.EstaEliminada))
            {
                entidad.Contenido = "Este comentario fue eliminado.";
                entidad.EstaEliminado = true;
                await _comentarioRepository.UpdateAsync(entidad);
            }
            else
            {
                entidad.EstaEliminado = true;
                await _comentarioRepository.UpdateAsync(entidad);
            }

            return true;
        }

        public async Task<List<ComentarioDto>> ObtenerPorPublicacionAsync(int publicacionId)
        {
            var lista = await _comentarioRepository.GetByPublicacionIdAsync(publicacionId);
            return _mapper.Map<List<ComentarioDto>>(lista);
        }
    }
}