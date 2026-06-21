using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;

namespace Feralnex.Sharp.Net.Extensions
{
    public static class ClientContextExtensions
    {
        public static ClientContext Hydrate(
            this ClientContext context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<int> operation,
            CompletionCallback<ClientContext> completionCallback,
            TransferCallback? resultCallback,
            byte[] buffer,
            int length,
            NativeList<byte> nativeBuffer,
            int flags,
            ReadOnlyEndPoint endPoint)
        {
            context.Hydrate(descriptor, errorCallback, operation, completionCallback, resultCallback, buffer, length, nativeBuffer, flags);
            context.EndPoint = endPoint;

            return context;
        }
    }
}
