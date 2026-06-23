namespace LinkUpPro.Core.Application.Dtos.SolicitudAmistad
{
    public class ResultadoOperacion
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = null!;

        public static ResultadoOperacion Ok(string mensaje) => new() { Exitoso = true, Mensaje = mensaje };
        public static ResultadoOperacion Error(string mensaje) => new() { Exitoso = false, Mensaje = mensaje };
    }
}