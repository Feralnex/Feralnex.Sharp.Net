using Microsoft.Extensions.Hosting;
using Feralnex.Sharp.Net.Communication;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Services;

namespace Feralnex.Sharp.Net
{
    public partial class Server : IHostedService, IServer
    {
        private ref struct Entry<TProtocol>
            where TProtocol : Protocol<TProtocol>
        {
            public readonly TProtocol Sender;
            public readonly ReadOnlyEndPoint EndPoint;
            public readonly IncomingPacket Packet;

            public Entry(TProtocol sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                Sender = sender;
                EndPoint = endPoint;
                Packet = packet;
            }
        }
    }
}
