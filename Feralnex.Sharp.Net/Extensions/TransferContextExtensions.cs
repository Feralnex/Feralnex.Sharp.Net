using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;
using System;

namespace Feralnex.Sharp.Net.Extensions
{
    public static class TransferContextExtensions
    {
        public static TransferContext<TResultType, TSocketContext, TDelegate> Hydrate<TResultType, TSocketContext, TDelegate>(
            this TransferContext<TResultType, TSocketContext, TDelegate> context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<TResultType> operation,
            CompletionCallback<TSocketContext> completionCallback,
            TDelegate? resultCallback,
            byte[] buffer,
            int length,
            NativeList<byte> nativeBuffer,
            int flags)
            where TSocketContext : TransferContext<TResultType, TSocketContext, TDelegate>
            where TDelegate : Delegate
        {
            context.Hydrate(descriptor, errorCallback, operation, completionCallback, resultCallback);
            context.Buffer = buffer;
            context.Length = (ulong)length;
            context.NativeBuffer = nativeBuffer;
            context.Flags = flags;

            return context;
        }
    }
}
