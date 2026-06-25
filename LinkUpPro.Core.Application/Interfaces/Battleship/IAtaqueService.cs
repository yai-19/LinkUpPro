using System.Threading.Tasks;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface IAtaqueService
    {
        Task RegistrarAtaqueAsync(int partidaId, string usuarioId, int fila, int columna);
    }
}