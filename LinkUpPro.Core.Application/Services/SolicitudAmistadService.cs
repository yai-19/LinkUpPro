using LinkUpPro.Core.Application.Dtos.SolicitudAmistad;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common.Enums.Social;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services
{
    public class SolicitudAmistadService : ISolicitudAmistadService
    {
        private readonly ISolicitudAmistadRepository _solicitudRepo;
        private readonly IAmistadRepository _amistadRepo;
        private readonly IUsuarioService _usuarioService;

        public SolicitudAmistadService(
            ISolicitudAmistadRepository solicitudRepo,
            IAmistadRepository amistadRepo,
            IUsuarioService usuarioService)
        {
            _solicitudRepo = solicitudRepo;
            _amistadRepo = amistadRepo;
            _usuarioService = usuarioService;
        }

        private async Task<bool> ExisteAmistadActivaAsync(string idA, string idB)
        {
            var (a, b) = OrdenarPareja(idA, idB);
            var amistades = await _amistadRepo.FindAsync(x => x.UsuarioUnoId == a && x.UsuarioDosId == b && x.Estado == EstadoAmistad.Activa);
            return amistades.Any();
        }

        private async Task<bool> ExisteSolicitudPendienteAsync(string idA, string idB)
        {
            var solicitudes = await _solicitudRepo.FindAsync(s =>
                s.Estado == EstadoSolicitud.EnEspera &&
                ((s.EmisorId == idA && s.ReceptorId == idB) ||
                (s.EmisorId == idB && s.ReceptorId == idA)));
            return solicitudes.Any();
        }

        private async Task<int> ContarAmigosEnComunAsync(string idA, string idB)
        {
            var amistadesA = await _amistadRepo.FindAsync(a => a.Estado == EstadoAmistad.Activa && (a.UsuarioUnoId == idA || a.UsuarioDosId == idA));
            var amigosA = amistadesA.Select(a => a.UsuarioUnoId == idA ? a.UsuarioDosId : a.UsuarioUnoId).ToList();

            var amistadesB = await _amistadRepo.FindAsync(a => a.Estado == EstadoAmistad.Activa && (a.UsuarioUnoId == idB || a.UsuarioDosId == idB));
            var amigosB = amistadesB.Select(a => a.UsuarioUnoId == idB ? a.UsuarioDosId : a.UsuarioUnoId).ToList();

            var enComun = amigosA.Intersect(amigosB).Where(id => id != idA && id != idB).ToList();
            if (!enComun.Any()) return 0;

            var usuariosActivos = await _usuarioService.ObtenerUsuariosActivosAsync();
            return usuariosActivos.Count(u => enComun.Contains(u.Id));
        }

        private static (string a, string b) OrdenarPareja(string id1, string id2)
        {
            return string.Compare(id1, id2, StringComparison.Ordinal) < 0 ? (id1, id2) : (id2, id1);
        }

        public async Task<List<SolicitudRecibidaDto>> ObtenerPendientesRecibidosAsync(string usuarioId)
        {
            var solicitudes = await _solicitudRepo.FindAsync(s => s.ReceptorId == usuarioId && s.Estado == EstadoSolicitud.EnEspera);
            solicitudes = solicitudes.OrderByDescending(s => s.FechaEnvio).ToList();

            var resultado = new List<SolicitudRecibidaDto>();
            foreach (var s in solicitudes)
            {
                var emisor = await _usuarioService.ObtenerUsuarioPorIdAsync(s.EmisorId);
                if (emisor == null || !emisor.EstaActivo) continue;
                if (await ExisteAmistadActivaAsync(s.EmisorId, usuarioId)) continue;

                resultado.Add(new SolicitudRecibidaDto
                {
                    Id = s.Id,
                    EmisorId = s.EmisorId,
                    EmisorNombre = emisor.Nombre,
                    EmisorApellidos = emisor.Apellidos,
                    EmisorUsername = emisor.Username,
                    EmisorFoto = emisor.Foto,
                    AmigosEnComun = await ContarAmigosEnComunAsync(s.EmisorId, usuarioId),
                    FechaEnvio = s.FechaEnvio
                });
            }
            return resultado;
        }

        public async Task<List<SolicitudEnviadaDto>> ObtenerEnviadasAsync(string usuarioId)
        {
            var solicitudes = await _solicitudRepo.FindAsync(s => s.EmisorId == usuarioId && s.Estado != EstadoSolicitud.Cancelada && s.VisibleParaEmisor);
            solicitudes = solicitudes.OrderByDescending(s => s.FechaEnvio).ToList();

            var resultado = new List<SolicitudEnviadaDto>();
            foreach (var s in solicitudes)
            {
                var receptor = await _usuarioService.ObtenerUsuarioPorIdAsync(s.ReceptorId);
                if (receptor == null || !receptor.EstaActivo) continue;

                resultado.Add(new SolicitudEnviadaDto
                {
                    Id = s.Id,
                    ReceptorId = s.ReceptorId,
                    ReceptorNombre = receptor.Nombre,
                    ReceptorApellidos = receptor.Apellidos,
                    ReceptorUsername = receptor.Username,
                    ReceptorFoto = receptor.Foto,
                    AmigosEnComun = await ContarAmigosEnComunAsync(s.EmisorId, s.ReceptorId),
                    FechaEnvio = s.FechaEnvio,
                    Estado = s.Estado,
                    FechaRespuesta = s.FechaRespuesta
                });
            }
            return resultado;
        }

        public async Task<int> ContarPendientesRecibidosAsync(string usuarioId)
        {
            var solicitudes = await _solicitudRepo.FindAsync(s => s.ReceptorId == usuarioId && s.Estado == EstadoSolicitud.EnEspera);
            var ids = solicitudes.Select(s => s.EmisorId).ToList();

            if (!ids.Any()) return 0;

            var activos = await _usuarioService.ObtenerUsuariosActivosAsync();
            return activos.Count(u => ids.Contains(u.Id));
        }

        public async Task<List<UsuarioDisponibleDto>> ObtenerUsuariosDisponiblesAsync(string usuarioId, string? filtroUsername = null)
        {
            var todosActivos = await _usuarioService.ObtenerUsuariosActivosAsync();
            todosActivos = todosActivos.Where(u => u.Id != usuarioId).ToList();

            var amistades = await _amistadRepo.FindAsync(a => a.Estado == EstadoAmistad.Activa && (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId));
            var amigosIds = amistades.Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId).ToList();

            var resultado = new List<UsuarioDisponibleDto>();
            foreach (var u in todosActivos)
            {
                if (amigosIds.Contains(u.Id)) continue;
                if (await ExisteSolicitudPendienteAsync(usuarioId, u.Id)) continue;

                if (!string.IsNullOrWhiteSpace(filtroUsername))
                {
                    var filtro = filtroUsername.Trim().ToLower();
                    if (!(u.Username?.ToLower().Contains(filtro) ?? false)) continue;
                }

                resultado.Add(new UsuarioDisponibleDto
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Apellidos = u.Apellidos,
                    Username = u.Username,
                    Foto = u.Foto,
                    AmigosEnComun = await ContarAmigosEnComunAsync(usuarioId, u.Id)
                });
            }
            return resultado;
        }

        public async Task<List<AmigoEnComunDto>> ObtenerAmigosEnComunAsync(string solicitudId, string usuarioId)
        {
            if (!int.TryParse(solicitudId, out int id)) return new();

            var solicitud = await _solicitudRepo.GetByIdAsync(id);
            if (solicitud == null) return new();

            if (solicitud.EmisorId != usuarioId && solicitud.ReceptorId != usuarioId)
                return new();

            string otroId = solicitud.EmisorId == usuarioId ? solicitud.ReceptorId : solicitud.EmisorId;

            var amistadesA = await _amistadRepo.FindAsync(a => a.Estado == EstadoAmistad.Activa && (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId));
            var amigosA = amistadesA.Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId).ToList();

            var amistadesB = await _amistadRepo.FindAsync(a => a.Estado == EstadoAmistad.Activa && (a.UsuarioUnoId == otroId || a.UsuarioDosId == otroId));
            var amigosB = amistadesB.Select(a => a.UsuarioUnoId == otroId ? a.UsuarioDosId : a.UsuarioUnoId).ToList();

            var enComunIds = amigosA.Intersect(amigosB).Where(i => i != usuarioId && i != otroId).ToList();

            var resultado = new List<AmigoEnComunDto>();
            foreach (var amigoId in enComunIds)
            {
                var user = await _usuarioService.ObtenerUsuarioPorIdAsync(amigoId);
                if (user == null || !user.EstaActivo) continue;
                resultado.Add(new AmigoEnComunDto
                {
                    Id = user.Id,
                    Nombre = user.Nombre,
                    Apellidos = user.Apellidos,
                    Username = user.Username,
                    Foto = user.Foto
                });
            }
            return resultado;
        }

        public async Task<ConfirmacionSolicitudDto?> ObtenerParaConfirmacionAsync(int solicitudId, string usuarioId)
        {
            var s = await _solicitudRepo.GetByIdAsync(solicitudId);
            if (s == null) return null;

            bool esEmisor = s.EmisorId == usuarioId;
            bool esReceptor = s.ReceptorId == usuarioId;
            if (!esEmisor && !esReceptor) return null;

            string otroId = esEmisor ? s.ReceptorId : s.EmisorId;
            var otro = await _usuarioService.ObtenerUsuarioPorIdAsync(otroId);
            if (otro == null) return null;

            string accion = esReceptor
                ? (s.Estado == EstadoSolicitud.EnEspera ? "Aceptar" : "")
                : (s.Estado == EstadoSolicitud.EnEspera ? "Cancelar" : "Eliminar");

            return new ConfirmacionSolicitudDto
            {
                Id = s.Id,
                OtroUsuarioNombre = otro.Nombre,
                OtroUsuarioApellidos = otro.Apellidos,
                OtroUsuarioUsername = otro.Username,
                OtroUsuarioFoto = otro.Foto,
                Accion = accion
            };
        }

        public async Task<ResultadoOperacion> EnviarSolicitudAsync(string emisorId, string receptorId)
        {
            if (emisorId == receptorId)
                return ResultadoOperacion.Error("No puede enviarse una solicitud a sí mismo.");

            var emisor = await _usuarioService.ObtenerUsuarioPorIdAsync(emisorId);
            var receptor = await _usuarioService.ObtenerUsuarioPorIdAsync(receptorId);

            if (emisor == null || !emisor.EstaActivo || receptor == null || !receptor.EstaActivo)
                return ResultadoOperacion.Error("No se puede enviar la solicitud porque uno de los usuarios se encuentra inactivo.");

            if (await ExisteAmistadActivaAsync(emisorId, receptorId))
                return ResultadoOperacion.Error("Este usuario ya forma parte de su lista de amigos.");

            var pendientes = await _solicitudRepo.FindAsync(s =>
                s.EmisorId == emisorId && s.ReceptorId == receptorId && s.Estado == EstadoSolicitud.EnEspera);
            if (pendientes.Any())
                return ResultadoOperacion.Error("Ya envió una solicitud de amistad a este usuario y se encuentra pendiente de respuesta.");

            var cruzadas = await _solicitudRepo.FindAsync(s =>
                s.EmisorId == receptorId && s.ReceptorId == emisorId && s.Estado == EstadoSolicitud.EnEspera);
            if (cruzadas.Any())
                return ResultadoOperacion.Error("Este usuario ya le envió una solicitud de amistad. Debe aceptarla o rechazarla desde sus solicitudes pendientes.");

            var solicitud = new SolicitudAmistad
            {
                EmisorId = emisorId,
                ReceptorId = receptorId,
                Estado = EstadoSolicitud.EnEspera,
                FechaEnvio = DateTime.UtcNow,
                VisibleParaEmisor = true
            };

            await _solicitudRepo.AddAsync(solicitud);
            return ResultadoOperacion.Ok("La solicitud de amistad fue enviada correctamente.");
        }

        public async Task<ResultadoOperacion> AceptarSolicitudAsync(int solicitudId, string receptorId)
        {
            var solicitud = await _solicitudRepo.GetByIdAsync(solicitudId);

            if (solicitud == null || solicitud.Estado != EstadoSolicitud.EnEspera)
                return ResultadoOperacion.Error("Esta solicitud ya no se encuentra disponible para ser aceptada.");

            if (solicitud.ReceptorId != receptorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            var emisor = await _usuarioService.ObtenerUsuarioPorIdAsync(solicitud.EmisorId);
            var receptorInfo = await _usuarioService.ObtenerUsuarioPorIdAsync(receptorId);

            if (emisor == null || !emisor.EstaActivo || receptorInfo == null || !receptorInfo.EstaActivo)
                return ResultadoOperacion.Error("No se puede aceptar la solicitud porque uno de los usuarios se encuentra inactivo.");

            if (await ExisteAmistadActivaAsync(solicitud.EmisorId, receptorId))
                return ResultadoOperacion.Error("Ya existe una amistad activa entre estos usuarios.");

            try
            {
                solicitud.Estado = EstadoSolicitud.Aceptada;
                solicitud.FechaRespuesta = DateTime.UtcNow;

                var (a, b) = OrdenarPareja(solicitud.EmisorId, receptorId);
                var amistadExistente = (await _amistadRepo.FindAsync(x => x.UsuarioUnoId == a && x.UsuarioDosId == b)).FirstOrDefault();

                if (amistadExistente == null)
                {
                    await _amistadRepo.AddAsync(new Amistad
                    {
                        UsuarioUnoId = a,
                        UsuarioDosId = b,
                        Estado = EstadoAmistad.Activa,
                        FechaCreacion = DateTime.UtcNow
                    });
                }
                else if (amistadExistente.Estado != EstadoAmistad.Activa)
                {
                    amistadExistente.Estado = EstadoAmistad.Activa;
                    amistadExistente.FechaEliminacion = null;
                    await _amistadRepo.UpdateAsync(amistadExistente);
                }

                await _solicitudRepo.UpdateAsync(solicitud);

                return ResultadoOperacion.Ok("La solicitud fue aceptada correctamente.");
            }
            catch
            {
                return ResultadoOperacion.Error("Ocurrió un error al procesar la solicitud. Inténtelo nuevamente.");
            }
        }

        public async Task<ResultadoOperacion> RechazarSolicitudAsync(int solicitudId, string receptorId)
        {
            var solicitud = await _solicitudRepo.GetByIdAsync(solicitudId);

            if (solicitud == null || solicitud.Estado != EstadoSolicitud.EnEspera)
                return ResultadoOperacion.Error("Esta solicitud ya no se encuentra disponible para ser rechazada.");

            if (solicitud.ReceptorId != receptorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            var emisor = await _usuarioService.ObtenerUsuarioPorIdAsync(solicitud.EmisorId);
            var receptorInfo = await _usuarioService.ObtenerUsuarioPorIdAsync(receptorId);

            if (emisor == null || !emisor.EstaActivo || receptorInfo == null || !receptorInfo.EstaActivo)
                return ResultadoOperacion.Error("No se puede rechazar la solicitud porque uno de los usuarios se encuentra inactivo.");

            solicitud.Estado = EstadoSolicitud.Rechazada;
            solicitud.FechaRespuesta = DateTime.UtcNow;
            await _solicitudRepo.UpdateAsync(solicitud);

            return ResultadoOperacion.Ok("La solicitud fue rechazada correctamente.");
        }

        public async Task<ResultadoOperacion> CancelarSolicitudAsync(int solicitudId, string emisorId)
        {
            var solicitud = await _solicitudRepo.GetByIdAsync(solicitudId);

            if (solicitud == null || solicitud.Estado != EstadoSolicitud.EnEspera)
                return ResultadoOperacion.Error("Esta solicitud ya no puede ser cancelada.");

            if (solicitud.EmisorId != emisorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            var emisorInfo = await _usuarioService.ObtenerUsuarioPorIdAsync(emisorId);
            var receptorInfo = await _usuarioService.ObtenerUsuarioPorIdAsync(solicitud.ReceptorId);

            if (emisorInfo == null || !emisorInfo.EstaActivo || receptorInfo == null || !receptorInfo.EstaActivo)
                return ResultadoOperacion.Error("No se puede cancelar la solicitud porque uno de los usuarios se encuentra inactivo.");

            solicitud.Estado = EstadoSolicitud.Cancelada;
            solicitud.FechaCancelacion = DateTime.UtcNow;
            await _solicitudRepo.UpdateAsync(solicitud);

            return ResultadoOperacion.Ok("La solicitud fue cancelada correctamente.");
        }

        public async Task<ResultadoOperacion> EliminarDelHistorialAsync(int solicitudId, string emisorId)
        {
            var solicitud = await _solicitudRepo.GetByIdAsync(solicitudId);

            if (solicitud == null)
                return ResultadoOperacion.Error("La solicitud no existe.");

            if (solicitud.EmisorId != emisorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            if (solicitud.Estado != EstadoSolicitud.Aceptada && solicitud.Estado != EstadoSolicitud.Rechazada)
                return ResultadoOperacion.Error("Solo se puede eliminar del historial una solicitud aceptada o rechazada.");

            if (!solicitud.VisibleParaEmisor)
                return ResultadoOperacion.Error("Esta solicitud ya fue eliminada de su historial.");

            solicitud.VisibleParaEmisor = false;
            await _solicitudRepo.UpdateAsync(solicitud);

            return ResultadoOperacion.Ok("La solicitud fue eliminada de su historial.");
        }
    }
}
