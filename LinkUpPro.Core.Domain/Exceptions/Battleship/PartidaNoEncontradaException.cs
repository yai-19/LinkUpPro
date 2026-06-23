namespace LinkUpPro.Core.Domain.Exceptions.Battleship
{
    public class PartidaNoEncontradaException : BattleshipDomainException
    {
        public PartidaNoEncontradaException()
            : base("La partida solicitada no existe.")
        {
        }
    }
}