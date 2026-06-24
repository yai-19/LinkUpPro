using LinkUpPro.Core.Application.Dtos.SolicitudAmistad;
using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Application.Interfaces
{
    /// <summary>
    /// Contrato para el servicio de solicitudes de amistad.
    /// Doc pág. 47 
    /// </summary>
    public interface ISolicitudAmistadService
    {
        // ─── Listados ─────────────────────────────────────────────────────────────
        Task<List<SolicitudRecibidaDto>> ObtenerPendientesRecibidosAsync(string usuarioId);
        Task<List<SolicitudEnviadaDto>> ObtenerEnviadasAsync(string usuarioId);
        Task<int> ContarPendientesRecibidosAsync(string usuarioId); // para el badge del menú
        Task<List<UsuarioDisponibleDto>> ObtenerUsuariosDisponiblesAsync(string usuarioId, string? filtroUsername);
        Task<List<AmigoEnComunDto>> ObtenerAmigosEnComunAsync(string solicitudId, string usuarioId);

        // ─── Acciones ─────────────────────────────────────────────────────────────
        Task<ResultadoOperacion> EnviarSolicitudAsync(string emisorId, string receptorId);
        Task<ResultadoOperacion> AceptarSolicitudAsync(int solicitudId, string receptorId);
        Task<ResultadoOperacion> RechazarSolicitudAsync(int solicitudId, string receptorId);
        Task<ResultadoOperacion> CancelarSolicitudAsync(int solicitudId, string emisorId);
        Task<ResultadoOperacion> EliminarDelHistorialAsync(int solicitudId, string emisorId);

        // ─── Confirmación (pantalla intermedia) ──────────────────────────────────
        Task<ConfirmacionSolicitudDto?> ObtenerParaConfirmacionAsync(int solicitudId, string usuarioId);
    }




    
}
