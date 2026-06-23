using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common;


namespace LinkUpPro.Core.Domain.Entities
{
    public class Amistad : BaseEntity
    {
        public EstadoAmistad Estado { get; set; } 
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEliminacion { get; set; }

        //fk
        public required string UsuarioUnoId { get; set; }
        // public Usuario UsuarioUno { get; set; }

        public required string UsuarioDosId { get; set; }
        //public Usuario UsuarioDos { get; set; }
    }
}
