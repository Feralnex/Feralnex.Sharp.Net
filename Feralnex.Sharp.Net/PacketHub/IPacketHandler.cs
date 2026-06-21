using Feralnex.Sharp.Net.Communication.Protocols;
using System.Collections.Generic;

namespace Feralnex.Sharp.Net
{
    public partial class PacketHub<TKey>
        where TKey : unmanaged
    {
        public interface IPacketHandler<TSender> : IEnumerable<Entry<TSender>> where TSender : Protocol<TSender> { }
    }
}
