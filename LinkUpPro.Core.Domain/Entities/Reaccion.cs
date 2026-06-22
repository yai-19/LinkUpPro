using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Common;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Reaccion : BaseEntity
    {
        public TipoReaccion TipoReaccion { get; set; } 

        // FK
        public int PublicacionId { get; set; }
        public required Publicacion Publicacion { get; set; }

        public required string UsuarioId { get; set; }
        //public Usuario Usuario { get; set; }
        public ICollection<Publicacion> Publicaciones { get; set; } = new List<Publicacion>();
    }
}
