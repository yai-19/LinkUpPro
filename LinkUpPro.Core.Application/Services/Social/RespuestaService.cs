using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class RespuestaService : GenericService<Respuesta, RespuestaDto>, IRespuestaService
    {
        private readonly IRespuestaRepository _respuestaRepository;
        private readonly IComentarioRepository _comentarioRepository;
        private readonly IMapper _mapper;

        public RespuestaService(
            IRespuestaRepository repository,
            IComentarioRepository comentarioRepository,
            IMapper mapper) : base(repository, mapper)
        {
            _respuestaRepository = repository;
            _comentarioRepository = comentarioRepository;
            _mapper = mapper;
        }

        public async Task<RespuestaDto?> CrearRespuestaAsync(RespuestaViewModel model, string usuarioId)
        {
            var comentario = await _comentarioRepository.GetByIdAsync(model.ComentarioId);
            if (comentario == null || comentario.EstaEliminado) return null;

            var entidad = new Respuesta
            {
                Contenido = model.Contenido.Trim(),
                ComentarioId = model.ComentarioId,
                Comentario = comentario,
                RespuestaPadreId = model.RespuestaPadreId,
                UsuarioId = usuarioId,
                FechaCreacion = DateTime.Now,
                EstaEditada = false,
                EstaEliminada = false
            };

            var resultado = await _respuestaRepository.AddAsync(entidad);
            return _mapper.Map<RespuestaDto>(resultado);
        }

        public async Task<RespuestaDto?> EditarRespuestaAsync(int id, RespuestaViewModel model, string usuarioId)
        {
            var entidad = await _respuestaRepository.GetByIdAsync(id);
            if (entidad == null || entidad.UsuarioId != usuarioId) return null;

            entidad.Contenido = model.Contenido.Trim();
            entidad.EstaEditada = true;
            entidad.FechaEdicion = DateTime.Now;

            await _respuestaRepository.UpdateAsync(entidad);
            return _mapper.Map<RespuestaDto>(entidad);
        }

        public async Task<bool> EliminarRespuestaAsync(int id, string usuarioId)
        {
            var entidad = await _respuestaRepository.GetByIdWithSubRespuestasAsync(id);
            if (entidad == null || entidad.UsuarioId != usuarioId) return false;

            entidad.EstaEliminada = true;
            await _respuestaRepository.UpdateAsync(entidad);
            return true;
        }
    }
}