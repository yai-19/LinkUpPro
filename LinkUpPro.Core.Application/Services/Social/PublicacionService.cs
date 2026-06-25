using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class PublicacionService : GenericService<Publicacion, PublicacionDto>, IPublicacionService
    {
        private readonly IPublicacionRepository _publicacionRepository;
        private readonly IGenericRepository<Amistad> _amistadRepository;
        private readonly IFileStorageService _fileStorage;
        private readonly IUsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public PublicacionService(
            IPublicacionRepository repository,
            IGenericRepository<Amistad> friendshipRepository,
            IFileStorageService fileStorage,
            IUsuarioService usuario,
            IMapper mapper) : base(repository, mapper)
        {
            _publicacionRepository = repository;
            _amistadRepository = friendshipRepository;
            _fileStorage = fileStorage;
            _usuarioService = usuario;
            _mapper = mapper;
        }

        public async Task<PublicacionDto?> CrearConMediosAsync(PublicacionViewModel model, string usuarioId)
        {
            string? rutaImagen = null;
            string? idYouTube = null;

            if (model.TipoContenido == TipoContenido.Imagen && model.ImagenArchivo != null)
            {
                rutaImagen = await _fileStorage.SaveImageAsync(model.ImagenArchivo, "posts");
            }

            if (model.TipoContenido == TipoContenido.VideoYouTube && !string.IsNullOrWhiteSpace(model.EnlaceYouTube))
            {
                var regex = new Regex(@"(?:youtu\.be\/|youtube\.com\/(?:embed\/|v\/|watch\?v=|\&v=))([^#\&\? ]+)");
                var match = regex.Match(model.EnlaceYouTube);
                if (match.Success)
                    idYouTube = match.Groups[1].Value;
                else
                    throw new ArgumentException("El enlace de YouTube proporcionado no tiene un formato válido.");
            }

            var dto = _mapper.Map<PublicacionDto>(model);
            dto.UsuarioId = usuarioId;
            dto.RutaImagen = rutaImagen;
            dto.IdVideoYouTube = idYouTube;
            dto.FechaCreacion = DateTime.Now;
            dto.EstaEliminada = false;

            return await AddAsync(dto);
        }

        public async Task<List<PublicacionFeedDto>> ObtenerFeedDetalladoAsync(
         string usuarioAutenticadoId, FeedFiltroViewModel filtros)
        {
            var amistades = await _amistadRepository.FindAsync(a =>
                a.Estado == EstadoAmistad.Activa &&
                (a.UsuarioUnoId == usuarioAutenticadoId || a.UsuarioDosId == usuarioAutenticadoId));

            var amigosIds = amistades
                .Select(a => a.UsuarioUnoId == usuarioAutenticadoId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToList();

            amigosIds.Add(usuarioAutenticadoId);

            var todasLasPublicaciones = await _publicacionRepository.GetFeedAsync(amigosIds, usuarioAutenticadoId);

            var publicacionesEntidades = todasLasPublicaciones
                .Where(p =>
                    (string.IsNullOrEmpty(filtros.TextoBusqueda) ||
                     p.Contenido.Contains(filtros.TextoBusqueda, StringComparison.OrdinalIgnoreCase)) &&
                    (!filtros.TipoContenidoFiltro.HasValue ||
                     (int)p.TipoContenido == filtros.TipoContenidoFiltro.Value) &&
                    (!filtros.FechaDesde.HasValue || p.FechaCreacion >= filtros.FechaDesde.Value) &&
                    (!filtros.FechaHasta.HasValue || p.FechaCreacion <= filtros.FechaHasta.Value.AddDays(1).AddTicks(-1)) &&
                    (!filtros.EstadoEdicionFiltro.HasValue ||
                    (filtros.EstadoEdicionFiltro == 1 && p.EstaEditada) ||
                    (filtros.EstadoEdicionFiltro == 2 && !p.EstaEditada)) &&
                    (!filtros.PublicacionIdFiltro.HasValue || p.Id == filtros.PublicacionIdFiltro.Value))
                .ToList();

            var todosLosIds = publicacionesEntidades
                .Select(p => p.UsuarioId)
                .Union(publicacionesEntidades
                    .SelectMany(p => p.Comentarios ?? Enumerable.Empty<Comentario>())
                    .Select(c => c.UsuarioId))
                .Union(publicacionesEntidades
                    .SelectMany(p => p.Comentarios ?? Enumerable.Empty<Comentario>())
                    .SelectMany(c => c.Respuestas ?? Enumerable.Empty<Respuesta>())
                    .Select(r => r.UsuarioId))
                .Distinct();

            var usuarios = await _usuarioService.ObtenerResumenesAsync(todosLosIds);

            string NombreDe(string id) =>
                usuarios.TryGetValue(id, out var u) ? u.Nombre : $"Usuario {id}";

            string? FotoDe(string id) =>
                usuarios.TryGetValue(id, out var u) ? u.Foto : null;

            var resultadoFeed = new List<PublicacionFeedDto>();

            foreach (var entidad in publicacionesEntidades)
            {
                var feedDto = new PublicacionFeedDto
                {
                    Publicacion = _mapper.Map<PublicacionDto>(entidad),
                    NombreAutor = NombreDe(entidad.UsuarioId),
                    FotoAutorUrl = FotoDe(entidad.UsuarioId),
                    TotalMeGusta = entidad.Reacciones?.Count(r => r.TipoReaccion == TipoReaccion.MeGusta) ?? 0,
                    TotalNoMeGusta = entidad.Reacciones?.Count(r => r.TipoReaccion == TipoReaccion.NoMeGusta) ?? 0
                };

                if (entidad.Comentarios != null)
                {
                    var comentariosVigentes = entidad.Comentarios.Where(c => !c.EstaEliminado).ToList();

                    foreach (var com in comentariosVigentes)
                    {
                        var comJerarquico = new ComentarioJerarquicoDto
                        {
                            Comentario = _mapper.Map<ComentarioDto>(com),
                            NombreAutor = NombreDe(com.UsuarioId),
                            FotoAutorUrl = FotoDe(com.UsuarioId)
                        };

                        if (com.Respuestas != null)
                        {
                            var todasLasRespuestas = com.Respuestas.Where(r => !r.EstaEliminada).ToList();

                            var dictRespuestas = todasLasRespuestas.Select(r => new RespuestaJerarquicaDto
                            {
                                Respuesta = _mapper.Map<RespuestaDto>(r),
                                NombreAutor = NombreDe(r.UsuarioId),
                                FotoAutorUrl = FotoDe(r.UsuarioId)
                            }).ToDictionary(r => r.Respuesta.Id);

                            foreach (var respNode in dictRespuestas.Values)
                            {
                                if (respNode.Respuesta.RespuestaPadreId.HasValue &&
                                    dictRespuestas.TryGetValue(respNode.Respuesta.RespuestaPadreId.Value, out var nodoPadre))
                                {
                                    nodoPadre.SubRespuestas.Add(respNode);
                                }
                                else
                                {
                                    comJerarquico.Respuestas.Add(respNode);
                                }
                            }
                        }

                        feedDto.ComentariosRaiz.Add(comJerarquico);
                    }
                }

                resultadoFeed.Add(feedDto);
            }

            return resultadoFeed;
        }


        public async Task<PublicacionDto?> EditarConMediosAsync(int id, PublicacionViewModel model, string usuarioId)
        {
            var entidad = await _publicacionRepository.GetByIdAsync(id);
            if (entidad == null || entidad.UsuarioId != usuarioId || entidad.EstaEliminada)
                return null;

            if (model.TipoContenido == TipoContenido.VideoYouTube && entidad.RutaImagen != null)
            {
                await _fileStorage.DeleteImageAsync(entidad.RutaImagen);
                entidad.RutaImagen = null;
            }

            if (model.TipoContenido == TipoContenido.Imagen)
            {
                entidad.IdVideoYouTube = null;
                entidad.EnlaceYouTube = null;

                if (model.ImagenArchivo != null)
                {
                    if (entidad.RutaImagen != null)
                        await _fileStorage.DeleteImageAsync(entidad.RutaImagen);

                    entidad.RutaImagen = await _fileStorage.SaveImageAsync(model.ImagenArchivo, "posts");
                }
            }

            if (model.TipoContenido == TipoContenido.VideoYouTube && !string.IsNullOrWhiteSpace(model.EnlaceYouTube))
            {
                var regex = new Regex(@"(?:youtu\.be\/|youtube\.com\/(?:embed\/|v\/|watch\?v=|\&v=))([^#\&\? ]+)");
                var match = regex.Match(model.EnlaceYouTube);
                if (!match.Success)
                    throw new ArgumentException("El enlace de YouTube proporcionado no tiene un formato válido.");

                entidad.IdVideoYouTube = match.Groups[1].Value;
                entidad.EnlaceYouTube = model.EnlaceYouTube;
            }

            entidad.Contenido = model.Contenido.Trim();
            entidad.TipoContenido = model.TipoContenido;
            entidad.Privacidad = model.Privacidad;
            entidad.PermiteComentarios = model.PermiteComentarios;
            entidad.EstaEditada = true;
            entidad.FechaEdicion = DateTime.Now;

            await _publicacionRepository.UpdateAsync(entidad);
            return _mapper.Map<PublicacionDto>(entidad);
        }
        public async Task<bool> EliminarPublicacionAsync(int id, string usuarioId)
        {
            var entidad = await _publicacionRepository.GetByIdAsync(id);
            if (entidad == null || entidad.UsuarioId != usuarioId) return false;

            entidad.EstaEliminada = true;
            await _publicacionRepository.UpdateAsync(entidad);
            return true;
        }
        
    }
}