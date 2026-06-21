using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;

namespace Feralnex.Sharp.Net.Extensions
{
    public static class NodeContextExtensions
    {
        public static NodeContext Hydrate(
            this NodeContext context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<int> operation,
            CompletionCallback<NodeContext> completionCallback,
            TransferCallback? resultCallback,
            byte[] buffer,
            int length,
            NativeList<byte> nativeBuffer,
            int flags,
            EndPoint endPoint)
        {
            context.Hydrate(descriptor, errorCallback, operation, completionCallback, resultCallback, buffer, length, nativeBuffer, flags);
            context.EndPoint = endPoint;

            return context;
        }

        public static NodeContext Hydrate(
            this NodeContext context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<int> operation,
            CompletionCallback<NodeContext> completionCallback,
            TransferCallback? resultCallback,
            byte[] buffer,
            int length,
            NativeList<byte> nativeBuffer,
            int flags,
            ReadOnlyEndPoint endPoint)
        {
            context.Hydrate(descriptor, errorCallback, operation, completionCallback, resultCallback, buffer, length, nativeBuffer, flags);
            context.ReadOnlyEndPoint = endPoint;

            return context;
        }
    }
}
