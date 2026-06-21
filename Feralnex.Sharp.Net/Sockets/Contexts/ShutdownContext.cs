using Feralnex.Sharp.Collections;

namespace Feralnex.Sharp.Net.Sockets.Contexts
{
    public class ShutdownContext : SocketContext<bool, ShutdownContext, ShutdownCallback>
    {
        protected static IPool<ShutdownContext> Pool { get; private set; }

        public ShutdownContext() : base() { }

        static ShutdownContext()
        {
            Pool = Pools.GetOrAdd(TrySelectThreadSafePool, OnPoolMissing);
        }

        protected override void OnCompleted()
            => CompletionCallback!(this);

        protected override void Release()
            => Pool.Release(this);
    }
}
