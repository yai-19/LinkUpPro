namespace LinkUpPro.Core.Application.Dtos.SolicitudAmistad
{
    public class ConfirmacionSolicitudDto
    {
        public int Id { get; set; }
        public string OtroUsuarioNombre { get; set; } = null!;
        public string OtroUsuarioApellidos { get; set; } = null!;
        public string? OtroUsuarioUsername { get; set; }
        public string? OtroUsuarioFoto { get; set; }
        public string Accion { get; set; } = null!; // "Aceptar" | "Rechazar" | "Cancelar" | "Eliminar"
    }
}