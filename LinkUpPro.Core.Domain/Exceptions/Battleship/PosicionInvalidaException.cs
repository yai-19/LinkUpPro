namespace LinkUpPro.Core.Domain.Exceptions.Battleship
{
    public class PosicionInvalidaException : BattleshipDomainException
    {
        public PosicionInvalidaException()
            : base("Debe cambiar la celda seleccionada o la dirección, ya que con la combinación actual el barco quedaría fuera del tablero.")
        {
        }

        public PosicionInvalidaException(string message) : base(message)
        {
        }
    }
}