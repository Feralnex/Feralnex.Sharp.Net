using Feralnex.Sharp.Net.Sockets.Contexts;

namespace Feralnex.Sharp.Net.Sockets
{
    public abstract partial class Socket
    {
        protected static partial class IOHandle
        {
            private class Entry
            {
                public SocketContexts? SocketContexts { get; set; }

                public void HandleCompletions()
                {
                    SocketContexts!.HandleCompletions();

                    SocketContextsPool.Release(SocketContexts);
                    EntryPool.Release(this);
                }
            }
        }
    }
}
