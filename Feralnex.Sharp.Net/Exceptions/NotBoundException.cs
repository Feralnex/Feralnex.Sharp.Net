using Feralnex.Sharp.Net.Localization;
using System;

namespace Feralnex.Sharp.Net.Exceptions
{
    public class NotBoundException : Exception
    {
        public NotBoundException() : base(ExceptionMessages.NotBound) { }
    }
}
