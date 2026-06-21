using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;
using System;

namespace Feralnex.Sharp.Net.Extensions
{
    public static class SocketContextExtensions
    {
        public static SocketContext Hydrate(
            this SocketContext context,
            nint descriptor,
            ErrorCallback? errorCallback)
        {
            context.Descriptor = descriptor;
            context.ErrorCallback = errorCallback;

            return context;
        }

        public static SocketContext<TResultType, TSocketContext, TDelegate> Hydrate<TResultType, TSocketContext, TDelegate>(
            this SocketContext<TResultType, TSocketContext, TDelegate> context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<TResultType> operation,
            CompletionCallback<TSocketContext> completionCallback,
            TDelegate? resultCallback)
            where TSocketContext : SocketContext<TResultType, TSocketContext, TDelegate>
            where TDelegate : Delegate
        {
            context.Hydrate(descriptor, errorCallback);
            context.Operation = operation;
            context.CompletionCallback = completionCallback;
            context.ResultCallback = resultCallback;

            return context;
        }
    }
}
