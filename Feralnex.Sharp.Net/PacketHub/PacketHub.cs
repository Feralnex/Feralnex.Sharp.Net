using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Communication;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Localization;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Feralnex.Sharp.Net
{
    public partial class PacketHub<TKey> : IHostedService
        where TKey : unmanaged
    {
        private readonly ILogger<PacketHub<TKey>> _logger;
        private readonly ByteOrderOptions _options;
        private readonly Server _server;
        private readonly Dictionary<TKey, PacketReceivedHandler<TCP>> _tcpPacketHandlers;
        private readonly Dictionary<TKey, PacketReceivedHandler<UDP>> _udpPacketHandlers;

        public bool InBigEndian => _options.InBigEndian;

        public PacketHub(ILogger<PacketHub<TKey>> logger,
            IOptions<ByteOrderOptions> options,
            Server server,
            IEnumerable<IPacketHandler<TCP>> tcpPacketHandlersToAdd,
            IEnumerable<IPacketHandler<UDP>> udpPacketHandlersToAdd)
        {
            _logger = logger;
            _options = options.Value;
            _server = server;
            _tcpPacketHandlers = new Dictionary<TKey, PacketReceivedHandler<TCP>>();
            _udpPacketHandlers = new Dictionary<TKey, PacketReceivedHandler<UDP>>();

            foreach (IPacketHandler<TCP> packetHandler in tcpPacketHandlersToAdd)
            {
                foreach (Entry<TCP> entry in packetHandler)
                {
                    if (!_tcpPacketHandlers.TryAdd(entry.Key, entry.Handler))
                        _logger.LogError(PacketHubMessages.DuplicatePacketHandler, entry.Key);
                }
            }

            foreach (IPacketHandler<UDP> packetHandler in udpPacketHandlersToAdd)
            {
                foreach (Entry<UDP> entry in packetHandler)
                    if (!_udpPacketHandlers.TryAdd(entry.Key, entry.Handler))
                        _logger.LogError(PacketHubMessages.DuplicatePacketHandler, entry.Key);
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation(string.Format(ServiceMessages.Starting, nameof(PacketHub<TKey>)));

            _server.TCPPacketReceived += OnTCPPacketReceived;
            _server.UDPPacketReceived += OnUDPPacketReceived;

            _logger.LogInformation(string.Format(ServiceMessages.Started, nameof(PacketHub<TKey>)));

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation(string.Format(ServiceMessages.Stopping, nameof(PacketHub<TKey>)));

            _server.TCPPacketReceived -= OnTCPPacketReceived;
            _server.UDPPacketReceived -= OnUDPPacketReceived;

            _logger.LogInformation(string.Format(ServiceMessages.Stopped, nameof(PacketHub<TKey>)));

            return Task.CompletedTask;
        }

        private void OnTCPPacketReceived(TCP tcpConnection, ReadOnlyEndPoint remoteEndPoint, IncomingPacket packet)
        {
            if (packet.TryRead(InBigEndian, out TKey key))
            {
                if (_tcpPacketHandlers.TryGetValue(key, out PacketReceivedHandler<TCP>? handler))
                    handler!(tcpConnection, remoteEndPoint, packet);
                else
                    _logger.LogError(string.Format(PacketHubMessages.MissingPacketHandler, key));
            }
            else
            {
                _logger.LogError(string.Format(PacketHubMessages.MissingKey, remoteEndPoint));
            }
        }

        private void OnUDPPacketReceived(UDP udpConnection, ReadOnlyEndPoint remoteEndPoint, IncomingPacket packet)
        {
            if (packet.TryRead(InBigEndian, out TKey key))
            {
                if (_udpPacketHandlers.TryGetValue(key, out PacketReceivedHandler<UDP>? handler))
                handler!(udpConnection, remoteEndPoint, packet);
                else
                    _logger.LogError(string.Format(PacketHubMessages.MissingPacketHandler, key));
            }
            else
            {
                _logger.LogError(string.Format(PacketHubMessages.MissingKey, remoteEndPoint));
            }
        }
    }
}
