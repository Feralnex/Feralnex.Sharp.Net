using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Localization;

namespace Feralnex.Sharp.Net.Exceptions
{
    public class NotConnectedException : PlatformException
    {
        public NotConnectedException(SocketError socketError) : base(socketError, string.Format(ExceptionMessages.NotConnected, socketError)) { }
    }
}
