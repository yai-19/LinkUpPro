using System;

namespace LinkUpPro.Core.Domain.Exceptions.Battleship
{
    public abstract class BattleshipDomainException : Exception
    {
        protected BattleshipDomainException(string message) : base(message)
        {
        }
    }
}