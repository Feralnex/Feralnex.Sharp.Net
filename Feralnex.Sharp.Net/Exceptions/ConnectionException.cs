using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Net.EndPoints;

namespace Feralnex.Sharp.Net.Exceptions
{
    public class ConnectionException : PlatformException
    {
        public ReadOnlyEndPoint EndPoint { get; private set; }

        public ConnectionException(int errorCode, EndPoint endPoint) : base(errorCode)
        {
            EndPoint = endPoint;
        }

        public ConnectionException(PlatformException exception, ReadOnlyEndPoint endPoint) : base(exception.Code, exception.Message)
        {
            EndPoint = endPoint;
        }
    }
}
