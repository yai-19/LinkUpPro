using LinkUpPro.Core.Domain.Common;
using LinkUpPro.Core.Domain.Common.Enums.Social;



namespace LinkUpPro.Core.Domain.Entities.Social
{
    public class Amistad : BaseEntity
    {
        public EstadoAmistad Estado { get; set; } 
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEliminacion { get; set; }

        public required string UsuarioUnoId { get; set; }

        public required string UsuarioDosId { get; set; }
       
    }
}
