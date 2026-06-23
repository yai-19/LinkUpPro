namespace LinkUpPro.Core.Domain.Exceptions.Battleship
{
    public class CeldaYaAtacadaException : BattleshipDomainException
    {
        public CeldaYaAtacadaException()
            : base("Esta celda ya fue atacada anteriormente.")
        {
        }
    }
}