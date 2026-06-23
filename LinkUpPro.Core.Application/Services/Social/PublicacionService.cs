using AutoMapper;
using LinkUpPro.Core.Application.Dtos.Social;
using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.ViewModels.Social;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace LinkUpPro.Core.Application.Services.Social
{
    public class PublicacionService : GenericService<Publicacion, PublicacionDto>, IPublicacionService
    {
        private readonly IGenericRepository<Publicacion> _publicacionRepository;
        private readonly IGenericRepository<Amistad> _amistadRepository;
        private readonly IMapper _mapper;
        private readonly string[] _extensionesValidas = { ".jpg", ".jpeg", ".png" };

        public PublicacionService(
            IGenericRepository<Publicacion> repository,
            IGenericRepository<Amistad> friendshipRepository,
            IMapper mapper) : base(repository, mapper)
        {
            _publicacionRepository = repository;
            _amistadRepository = friendshipRepository;
            _mapper = mapper;
        }

        public async Task<PublicacionDto?> CrearConMediosAsync(PublicacionViewModel model, string usuarioId)
        {
            string? rutaImagen = null;
            string? idYouTube = null;

            if (model.TipoContenido == TipoContenido.Imagen && model.ImagenArchivo != null)
            {
                if (model.ImagenArchivo.Length > 5 * 1024 * 1024)
                    throw new ArgumentException("El archivo supera el límite máximo permitido de 5MB."); 

                var extension = Path.GetExtension(model.ImagenArchivo.FileName).ToLower();
                if (!_extensionesValidas.Contains(extension))
                    throw new ArgumentException("Formato de imagen no válido. Solo se permiten .jpg, .jpeg o .png."); 

                string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "posts");
                if (!Directory.Exists(carpetaDestino)) Directory.CreateDirectory(carpetaDestino);

                string nombreUnico = $"{Guid.NewGuid()}{extension}";
                string rutaFisica = Path.Combine(carpetaDestino, nombreUnico);

                using (var stream = new FileStream(rutaFisica, FileMode.Create))
                {
                    await model.ImagenArchivo.CopyToAsync(stream);
                }
                rutaImagen = $"/uploads/posts/{nombreUnico}";
            }

            if (model.TipoContenido == TipoContenido.VideoYouTube && !string.IsNullOrWhiteSpace(model.EnlaceYouTube))
            {
                var regex = new Regex(@"(?:youtu\.be\/|youtube\.com\/(?:embed\/|v\/|watch\?v=|\&v=))([^#\&\? ]+)");
                var match = regex.Match(model.EnlaceYouTube);
                if (match.Success)
                {
                    idYouTube = match.Groups[1].Value;
                }
                else
                {
                    throw new ArgumentException("El enlace de YouTube proporcionado no tiene un formato válido."); 
                }
            }

            var dto = _mapper.Map<PublicacionDto>(model);
            dto.UsuarioId = usuarioId;
            dto.RutaImagen = rutaImagen;
            dto.IdVideoYouTube = idYouTube;
            dto.FechaCreacion = DateTime.Now;
            dto.EstaEliminada = false;

            return await AddAsync(dto);
        }

        public async Task<List<PublicacionFeedDto>> ObtenerFeedDetalladoAsync(string usuarioAutenticadoId, FeedFiltroViewModel filtros)
        {
            var amistades = await _amistadRepository.FindAsync(a => a.Estado == EstadoAmistad.Activa &&
                (a.UsuarioUnoId == usuarioAutenticadoId || a.UsuarioDosId == usuarioAutenticadoId));

            var amigosIds = amistades
                .Select(a => a.UsuarioUnoId == usuarioAutenticadoId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToList();

            amigosIds.Add(usuarioAutenticadoId); 

            var publicacionesEntidades = await _publicacionRepository.FindAsync(p =>
                !p.EstaEliminada &&
                amigosIds.Contains(p.UsuarioId) &&
                (string.IsNullOrEmpty(filtros.TextoBusqueda) || p.Contenido.Contains(filtros.TextoBusqueda)) &&
                (!filtros.TipoContenidoFiltro.HasValue || (int)p.TipoContenido == filtros.TipoContenidoFiltro.Value) &&
                (!filtros.FechaDesde.HasValue || p.FechaCreacion >= filtros.FechaDesde.Value));

            publicacionesEntidades = publicacionesEntidades.OrderByDescending(p => p.FechaCreacion).ToList();

            var resultadoFeed = new List<PublicacionFeedDto>();

            foreach (var entidad in publicacionesEntidades)
            {
                var feedDto = new PublicacionFeedDto
                {
                    Publicacion = _mapper.Map<PublicacionDto>(entidad),
                    NombreAutor = $"Usuario {entidad.UsuarioId}", 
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
                            NombreAutor = $"Comentarista {com.UsuarioId}"
                        };

                        if (com.Respuestas != null)
                        {
                            var todasLasRespuestas = com.Respuestas.Where(r => !r.EstaEliminada).ToList();

                            var dictRespuestas = todasLasRespuestas.Select(r => new RespuestaJerarquicaDto
                            {
                                Respuesta = _mapper.Map<RespuestaDto>(r),
                                NombreAutor = $"Usuario {r.UsuarioId}"
                            }).ToDictionary(r => r.Respuesta.Id);

                            foreach (var respNode in dictRespuestas.Values)
                            {
                                if (respNode.Respuesta.RespuestaPadreId.HasValue)
                                {
                                    if (dictRespuestas.TryGetValue(respNode.Respuesta.RespuestaPadreId.Value, out var nodoPadre))
                                    {
                                        nodoPadre.SubRespuestas.Add(respNode);
                                    }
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
    }
}