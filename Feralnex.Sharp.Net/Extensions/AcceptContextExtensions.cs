using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Sockets;
using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;

namespace Feralnex.Sharp.Net.Extensions
{
    public static class AcceptContextExtensions
    {
        public static AcceptContext Hydrate(
            this AcceptContext context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<Client> operation,
            CompletionCallback<AcceptContext> completionCallback,
            AcceptCallback? resultCallback,
            EndPoint endPoint,
            nint remoteDescriptor,
            EndPoint localEndPoint)
        {
            context.Hydrate(descriptor, errorCallback, operation, completionCallback, resultCallback, endPoint);
            context.RemoteSocket = remoteDescriptor;
            context.LocalEndPoint = localEndPoint;

            return context;
        }
    }
}
