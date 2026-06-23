namespace LinkUpPro.Core.Domain.Exceptions.Battleship
{
    public class BarcoSuperpuestoException : BattleshipDomainException
    {
        public BarcoSuperpuestoException()
            : base("Debe cambiar la celda seleccionada o la dirección, ya que con la combinación actual el barco quedaría posicionado encima de otro barco.")
        {
        }
    }
}