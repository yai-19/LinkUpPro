namespace LinkUpPro.Core.Domain.Exceptions.Battleship
{
    public class AccesoDenegadoException : BattleshipDomainException
    {
        public AccesoDenegadoException() : base("No posee permisos para realizar esta acción.")
        {
        }
    }
}
