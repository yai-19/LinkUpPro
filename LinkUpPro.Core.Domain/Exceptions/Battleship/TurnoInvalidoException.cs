namespace LinkUpPro.Core.Domain.Exceptions.Battleship
{
    public class TurnoInvalidoException : BattleshipDomainException
    {
        public TurnoInvalidoException()
            : base("No es su turno de atacar.")
        {
        }
    }
}