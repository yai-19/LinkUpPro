namespace LinkUpPro.Core.Domain.Settings
{
    public class EmailSettings
    {
        public string Servidor { get; set; } = null!;
        public int Puerto { get; set; }
        public string CorreoRemitente { get; set; } = null!;
        public string NombreRemitente { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
    }
}
