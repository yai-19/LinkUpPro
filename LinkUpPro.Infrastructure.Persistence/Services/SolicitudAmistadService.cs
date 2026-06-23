using LinkUpPro.Core.Application.Dtos.SolicitudAmistad;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Services
{
    public class SolicitudAmistadService : ISolicitudAmistadService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<AppUser> _userManager;

        public SolicitudAmistadService(ApplicationDbContext db, UserManager<AppUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }



        /// <summary>
        /// Verifica si existe una amistad activa entre dos usuarios.
        /// </summary>
        private async Task<bool> ExisteAmistadActivaAsync(string idA, string idB)
        {
            var (a, b) = OrdenarPareja(idA, idB);
            return await _db.Amistades.AnyAsync(x =>
                x.UsuarioUnoId == a && x.UsuarioDosId == b && x.Estado == LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa);
        }


        private async Task<bool> ExisteSolicitudPendienteAsync(string idA, string idB)
        {
            return await _db.SolicitudesAmistad.AnyAsync(s =>
                s.Estado == EstadoSolicitud.EnEspera &&
                ((s.EmisorId == idA && s.ReceptorId == idB) ||
                 (s.EmisorId == idB && s.ReceptorId == idA)));
        }


        private async Task<int> ContarAmigosEnComunAsync(string idA, string idB)
        {
            // Amigos de A (activos)
            var amigosA = await _db.Amistades
                .Where(a => a.Estado == LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa && (a.UsuarioUnoId == idA || a.UsuarioDosId == idA))
                .Select(a => a.UsuarioUnoId == idA ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToListAsync();

            // Amigos de B (activos)
            var amigosB = await _db.Amistades
                .Where(a => a.Estado == LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa && (a.UsuarioUnoId == idB || a.UsuarioDosId == idB))
                .Select(a => a.UsuarioUnoId == idB ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToListAsync();

            // Intersección: amigos de ambos que tengan cuenta activa y no sean A ni B
            var enComun = amigosA.Intersect(amigosB)
                .Where(id => id != idA && id != idB)
                .ToList();

            if (!enComun.Any()) return 0;

            // Verificar que las cuentas de los amigos en común estén activas
            var activos = await _userManager.Users
                .Where(u => enComun.Contains(u.Id) && u.EstaActivo)
                .CountAsync();

            return activos;
        }

        /// <summary>
        /// Garantiza pareja canónica A < B para unicidad en Amistades.
        /// </summary>
        private static (string a, string b) OrdenarPareja(string id1, string id2)
        {
            return string.Compare(id1, id2, StringComparison.Ordinal) < 0
                ? (id1, id2)
                : (id2, id1);
        }



        public async Task<List<SolicitudRecibidaDto>> ObtenerPendientesRecibidosAsync(string usuarioId)
        {

            var solicitudes = await _db.SolicitudesAmistad
                .Where(s => s.ReceptorId == usuarioId
                         && s.Estado == EstadoSolicitud.EnEspera)
                .OrderByDescending(s => s.FechaEnvio)
                .ToListAsync();

            var resultado = new List<SolicitudRecibidaDto>();
            foreach (var s in solicitudes)
            {
                var emisor = await _userManager.FindByIdAsync(s.EmisorId);
                if (emisor == null || !emisor.EstaActivo) continue;


                if (await ExisteAmistadActivaAsync(s.EmisorId, usuarioId)) continue;

                resultado.Add(new SolicitudRecibidaDto
                {
                    Id = s.Id,
                    EmisorId = s.EmisorId,
                    EmisorNombre = emisor.Nombre,
                    EmisorApellidos = emisor.Apellidos,
                    EmisorUsername = emisor.UserName,
                    EmisorFoto = emisor.FotoPerfilURL,
                    AmigosEnComun = await ContarAmigosEnComunAsync(s.EmisorId, usuarioId),
                    FechaEnvio = s.FechaEnvio
                });
            }
            return resultado;
        }

        public async Task<List<SolicitudEnviadaDto>> ObtenerEnviadasAsync(string usuarioId)
        {

            var solicitudes = await _db.SolicitudesAmistad
                .Where(s => s.EmisorId == usuarioId
                         && s.Estado != EstadoSolicitud.Cancelada
                         && s.VisibleParaEmisor)
                .OrderByDescending(s => s.FechaEnvio)
                .ToListAsync();

            var resultado = new List<SolicitudEnviadaDto>();
            foreach (var s in solicitudes)
            {
                var receptor = await _userManager.FindByIdAsync(s.ReceptorId);
                if (receptor == null || !receptor.EstaActivo) continue;

                resultado.Add(new SolicitudEnviadaDto
                {
                    Id = s.Id,
                    ReceptorId = s.ReceptorId,
                    ReceptorNombre = receptor.Nombre,
                    ReceptorApellidos = receptor.Apellidos,
                    ReceptorUsername = receptor.UserName,
                    ReceptorFoto = receptor.FotoPerfilURL,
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

            var ids = await _db.SolicitudesAmistad
                .Where(s => s.ReceptorId == usuarioId && s.Estado == EstadoSolicitud.EnEspera)
                .Select(s => s.EmisorId)
                .ToListAsync();

            // Filtrar cuentas inactivas
            int count = 0;
            foreach (var emisorId in ids)
            {
                var emisor = await _userManager.FindByIdAsync(emisorId);
                if (emisor != null && emisor.EstaActivo) count++;
            }
            return count;
        }

        public async Task<List<UsuarioDisponibleDto>> ObtenerUsuariosDisponiblesAsync(string usuarioId, string? filtroUsername)
        {

            var todosActivos = await _userManager.Users
                .Where(u => u.EstaActivo && u.Id != usuarioId)
                .ToListAsync();

            // Amigos actuales del usuario
            var amigosIds = await _db.Amistades
                .Where(a => a.Estado == LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa && (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId))
                .Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToListAsync();

            var resultado = new List<UsuarioDisponibleDto>();
            foreach (var u in todosActivos)
            {
                // Excluir amigos activos
                if (amigosIds.Contains(u.Id)) continue;

                // Excluir usuarios con solicitud pendiente en cualquier dirección
                if (await ExisteSolicitudPendienteAsync(usuarioId, u.Id)) continue;

                // Filtro por nombre de usuario (parcial, case-insensitive)
                if (!string.IsNullOrWhiteSpace(filtroUsername))
                {
                    var filtro = filtroUsername.Trim().ToLower();
                    if (!(u.UserName?.ToLower().Contains(filtro) ?? false)) continue;
                }

                resultado.Add(new UsuarioDisponibleDto
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Apellidos = u.Apellidos,
                    Username = u.UserName,
                    Foto = u.FotoPerfilURL,
                    AmigosEnComun = await ContarAmigosEnComunAsync(usuarioId, u.Id)
                });
            }
            return resultado;
        }

        public async Task<List<AmigoEnComunDto>> ObtenerAmigosEnComunAsync(string solicitudId, string usuarioId)
        {
            if (!int.TryParse(solicitudId, out int id)) return new();

            var solicitud = await _db.SolicitudesAmistad.FindAsync(id);
            if (solicitud == null) return new();

            // Determinar el "otro" usuario en la solicitud
            string otroId = solicitud.EmisorId == usuarioId ? solicitud.ReceptorId : solicitud.EmisorId;

            var amigosA = await _db.Amistades
                .Where(a => a.Estado == LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa && (a.UsuarioUnoId == usuarioId || a.UsuarioDosId == usuarioId))
                .Select(a => a.UsuarioUnoId == usuarioId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToListAsync();

            var amigosB = await _db.Amistades
                .Where(a => a.Estado == LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa && (a.UsuarioUnoId == otroId || a.UsuarioDosId == otroId))
                .Select(a => a.UsuarioUnoId == otroId ? a.UsuarioDosId : a.UsuarioUnoId)
                .ToListAsync();

            var enComunIds = amigosA.Intersect(amigosB)
                .Where(i => i != usuarioId && i != otroId)
                .ToList();

            var resultado = new List<AmigoEnComunDto>();
            foreach (var amigoId in enComunIds)
            {
                var user = await _userManager.FindByIdAsync(amigoId);
                if (user == null || !user.EstaActivo) continue;
                resultado.Add(new AmigoEnComunDto
                {
                    Id = user.Id,
                    Nombre = user.Nombre,
                    Apellidos = user.Apellidos,
                    Username = user.UserName,
                    Foto = user.FotoPerfilURL
                });
            }
            return resultado;
        }

        public async Task<ConfirmacionSolicitudDto?> ObtenerParaConfirmacionAsync(int solicitudId, string usuarioId)
        {
            var s = await _db.SolicitudesAmistad.FindAsync(solicitudId);
            if (s == null) return null;

            bool esEmisor = s.EmisorId == usuarioId;
            bool esReceptor = s.ReceptorId == usuarioId;
            if (!esEmisor && !esReceptor) return null;

            string otroId = esEmisor ? s.ReceptorId : s.EmisorId;
            var otro = await _userManager.FindByIdAsync(otroId);
            if (otro == null) return null;

            string accion = esReceptor
                ? (s.Estado == EstadoSolicitud.EnEspera ? "Aceptar" : "")
                : (s.Estado == EstadoSolicitud.EnEspera ? "Cancelar" : "Eliminar");

            return new ConfirmacionSolicitudDto
            {
                Id = s.Id,
                OtroUsuarioNombre = otro.Nombre,
                OtroUsuarioApellidos = otro.Apellidos,
                OtroUsuarioUsername = otro.UserName,
                OtroUsuarioFoto = otro.FotoPerfilURL,
                Accion = accion
            };
        }



        public async Task<ResultadoOperacion> EnviarSolicitudAsync(string emisorId, string receptorId)
        {

            if (emisorId == receptorId)
                return ResultadoOperacion.Error("No puede enviarse una solicitud a sí mismo.");

            var emisor = await _userManager.FindByIdAsync(emisorId);
            var receptor = await _userManager.FindByIdAsync(receptorId);

            if (emisor == null || !emisor.EstaActivo || receptor == null || !receptor.EstaActivo)
                return ResultadoOperacion.Error("No se puede enviar la solicitud porque uno de los usuarios se encuentra inactivo.");

            if (await ExisteAmistadActivaAsync(emisorId, receptorId))
                return ResultadoOperacion.Error("Este usuario ya forma parte de su lista de amigos.");

            // Verificar solicitud pendiente en cualquier dirección
            var pendienteDeEmisor = await _db.SolicitudesAmistad.AnyAsync(s =>
                s.EmisorId == emisorId && s.ReceptorId == receptorId && s.Estado == EstadoSolicitud.EnEspera);
            if (pendienteDeEmisor)
                return ResultadoOperacion.Error("Ya envió una solicitud de amistad a este usuario y se encuentra pendiente de respuesta.");

            var pendienteDeReceptor = await _db.SolicitudesAmistad.AnyAsync(s =>
                s.EmisorId == receptorId && s.ReceptorId == emisorId && s.Estado == EstadoSolicitud.EnEspera);
            if (pendienteDeReceptor)
                return ResultadoOperacion.Error("Este usuario ya le envió una solicitud de amistad. Debe aceptarla o rechazarla desde sus solicitudes pendientes.");


            var solicitud = new SolicitudAmistad
            {
                EmisorId = emisorId,
                ReceptorId = receptorId,
                Estado = EstadoSolicitud.EnEspera,
                FechaEnvio = DateTime.UtcNow,
                VisibleParaEmisor = true
            };

            _db.SolicitudesAmistad.Add(solicitud);
            await _db.SaveChangesAsync();

            return ResultadoOperacion.Ok("La solicitud de amistad fue enviada correctamente.");
        }

        public async Task<ResultadoOperacion> AceptarSolicitudAsync(int solicitudId, string receptorId)
        {

            var solicitud = await _db.SolicitudesAmistad.FindAsync(solicitudId);

            if (solicitud == null || solicitud.Estado != EstadoSolicitud.EnEspera)
                return ResultadoOperacion.Error("Esta solicitud ya no se encuentra disponible para ser aceptada.");

            if (solicitud.ReceptorId != receptorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            var emisor = await _userManager.FindByIdAsync(solicitud.EmisorId);
            var receptor = await _userManager.FindByIdAsync(receptorId);

            if (emisor == null || !emisor.EstaActivo || receptor == null || !receptor.EstaActivo)
                return ResultadoOperacion.Error("No se puede aceptar la solicitud porque uno de los usuarios se encuentra inactivo.");

            // Validar que no haya amistad activa ya (race condition)
            if (await ExisteAmistadActivaAsync(solicitud.EmisorId, receptorId))
                return ResultadoOperacion.Error("Ya existe una amistad activa entre estos usuarios.");

            try
            {
                // 1. Cambiar estado a Aceptada
                solicitud.Estado = EstadoSolicitud.Aceptada;
                solicitud.FechaRespuesta = DateTime.UtcNow;

                // 2. Crear o reactivar amistad
                var (a, b) = OrdenarPareja(solicitud.EmisorId, receptorId);
                var amistadExistente = await _db.Amistades
                    .FirstOrDefaultAsync(x => x.UsuarioUnoId == a && x.UsuarioDosId == b);

                if (amistadExistente == null)
                {
                    // Crear nueva amistad
                    _db.Amistades.Add(new Amistad
                    {
                        UsuarioUnoId = a,
                        UsuarioDosId = b,
                        Estado = LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa,
                        FechaCreacion = DateTime.UtcNow
                    });
                }
                else if (amistadExistente.Estado != LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa)
                {
                    // Reactivar amistad anterior eliminada
                    amistadExistente.Estado = LinkUpPro.Core.Domain.Common.Enums.EstadoAmistad.Activa;
                    amistadExistente.FechaEliminacion = null;
                }

                await _db.SaveChangesAsync();

                return ResultadoOperacion.Ok("La solicitud fue aceptada correctamente.");
            }
            catch
            {
                return ResultadoOperacion.Error("Ocurrió un error al procesar la solicitud. Inténtelo nuevamente.");
            }
        }

        public async Task<ResultadoOperacion> RechazarSolicitudAsync(int solicitudId, string receptorId)
        {

            var solicitud = await _db.SolicitudesAmistad.FindAsync(solicitudId);

            if (solicitud == null || solicitud.Estado != EstadoSolicitud.EnEspera)
                return ResultadoOperacion.Error("Esta solicitud ya no se encuentra disponible para ser rechazada.");

            if (solicitud.ReceptorId != receptorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            var emisor = await _userManager.FindByIdAsync(solicitud.EmisorId);
            var receptor = await _userManager.FindByIdAsync(receptorId);

            if (emisor == null || !emisor.EstaActivo || receptor == null || !receptor.EstaActivo)
                return ResultadoOperacion.Error("No se puede rechazar la solicitud porque uno de los usuarios se encuentra inactivo.");


            solicitud.Estado = EstadoSolicitud.Rechazada;
            solicitud.FechaRespuesta = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return ResultadoOperacion.Ok("La solicitud fue rechazada correctamente.");
        }

        public async Task<ResultadoOperacion> CancelarSolicitudAsync(int solicitudId, string emisorId)
        {

            var solicitud = await _db.SolicitudesAmistad.FindAsync(solicitudId);

            if (solicitud == null || solicitud.Estado != EstadoSolicitud.EnEspera)
                return ResultadoOperacion.Error("Esta solicitud ya no puede ser cancelada.");

            if (solicitud.EmisorId != emisorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            var emisor = await _userManager.FindByIdAsync(emisorId);
            var receptor = await _userManager.FindByIdAsync(solicitud.ReceptorId);

            if (emisor == null || !emisor.EstaActivo || receptor == null || !receptor.EstaActivo)
                return ResultadoOperacion.Error("No se puede cancelar la solicitud porque uno de los usuarios se encuentra inactivo.");


            solicitud.Estado = EstadoSolicitud.Cancelada;
            solicitud.FechaCancelacion = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return ResultadoOperacion.Ok("La solicitud fue cancelada correctamente.");
        }

        public async Task<ResultadoOperacion> EliminarDelHistorialAsync(int solicitudId, string emisorId)
        {

            var solicitud = await _db.SolicitudesAmistad.FindAsync(solicitudId);

            if (solicitud == null)
                return ResultadoOperacion.Error("La solicitud no existe.");

            if (solicitud.EmisorId != emisorId)
                return ResultadoOperacion.Error("No posee permisos para realizar esta acción sobre la solicitud.");

            if (solicitud.Estado != EstadoSolicitud.Aceptada && solicitud.Estado != EstadoSolicitud.Rechazada)
                return ResultadoOperacion.Error("Solo se puede eliminar del historial una solicitud aceptada o rechazada.");

            if (!solicitud.VisibleParaEmisor)
                return ResultadoOperacion.Error("Esta solicitud ya fue eliminada de su historial.");


            solicitud.VisibleParaEmisor = false;
            await _db.SaveChangesAsync();

            return ResultadoOperacion.Ok("La solicitud fue eliminada de su historial.");
        }
    }
}

