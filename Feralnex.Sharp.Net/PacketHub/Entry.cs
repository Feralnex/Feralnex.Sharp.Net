using Microsoft.Extensions.Hosting;
using Feralnex.Sharp.Net.Communication.Protocols;

namespace Feralnex.Sharp.Net
{
    public partial class PacketHub<TKey> : IHostedService
        where TKey : unmanaged
    {
        public struct Entry<TSender> where TSender : Protocol<TSender>
        {
            public TKey Key { get; init; }
            public PacketReceivedHandler<TSender> Handler { get; init; }

            public Entry(TKey key, PacketReceivedHandler<TSender> handler)
            {
                Key = key;
                Handler = handler;
            }
        }
    }
}
