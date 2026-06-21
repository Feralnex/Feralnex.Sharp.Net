using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;
using System;

namespace Feralnex.Sharp.Net.Extensions
{
    public static class ConnectContextExtensions
    {
        public static ConnectContext<TResultType, TSocketContext, TDelegate> Hydrate<TResultType, TSocketContext, TDelegate>(
            this ConnectContext<TResultType, TSocketContext, TDelegate> context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<TResultType> operation,
            CompletionCallback<TSocketContext> completionCallback,
            TDelegate? resultCallback,
            EndPoint endPoint)
            where TSocketContext : ConnectContext<TResultType, TSocketContext, TDelegate>
            where TDelegate : Delegate
        {
            context.Hydrate(descriptor, errorCallback, operation, completionCallback, resultCallback);
            context.EndPoint = endPoint;

            return context;
        }

        public static ConnectContext<TResultType, TSocketContext, TDelegate> Hydrate<TResultType, TSocketContext, TDelegate>(
            this ConnectContext<TResultType, TSocketContext, TDelegate> context,
            nint descriptor,
            ErrorCallback? errorCallback,
            Operation<TResultType> operation,
            CompletionCallback<TSocketContext> completionCallback,
            TDelegate? resultCallback,
            ReadOnlyEndPoint endPoint)
            where TSocketContext : ConnectContext<TResultType, TSocketContext, TDelegate>
            where TDelegate : Delegate
        {
            context.Hydrate(descriptor, errorCallback, operation, completionCallback, resultCallback);
            context.ReadOnlyEndPoint = endPoint;

            return context;
        }
    }
}
