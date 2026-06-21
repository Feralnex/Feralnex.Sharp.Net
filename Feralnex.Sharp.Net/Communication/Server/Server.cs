using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Communication;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Localization;
using Feralnex.Sharp.Net.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Feralnex.Sharp.Net
{
    public partial class Server : IHostedService, IServer
    {
        public event IncomingConnectionHandler<TCP> IncomingConnection
        {
            add => _tcpListener.IncomingConnection += value;
            remove => _tcpListener.IncomingConnection -= value;
        }
        public event PacketReceivedHandler<TCP> TCPPacketReceived
        {
            add => _tcpPacketReceivedListeners.Add(value);
            remove => _tcpPacketReceivedListeners.Remove(value);
        }
        public event FailedToReceiveHandler<TCP> TCPFailedToReceive
        {
            add => _tcpFailedToReceiveListeners.Add(value);
            remove => _tcpFailedToReceiveListeners.Remove(value);
        }
        public event PacketReceivedHandler<UDP> UDPPacketReceived
        {
            add => _udpPeer.PacketReceived += value;
            remove => _udpPeer.PacketReceived -= value;
        }
        public event FailedToReceiveHandler<UDP> UDPFailedToReceive
        {
            add => _udpPeer.FailedToReceive += value;
            remove => _udpPeer.FailedToReceive -= value;
        }
        public event FailedToSendHandler<TCP> TCPFailedToSend
        {
            add => _tcpFailedToSendListeners.Add(value);
            remove => _tcpFailedToSendListeners.Remove(value);
        }
        public event FailedToSendHandler<UDP> UDPFailedToSend
        {
            add => _udpPeer.FailedToSend += value;
            remove => _udpPeer.FailedToSend -= value;
        }
        public event DisconnectedHandler<TCP> Diconnected
        {
            add => _disconnectedListeners.Add(value);
            remove => _disconnectedListeners.Remove(value);
        }
        public event FailedToDisconnectHandler<TCP> FailedToDisconnect
        {
            add => _failedToDisconnectListeners.Add(value);
            remove => _failedToDisconnectListeners.Remove(value);
        }
        public event ClosedHandler<TCP> Closed
        {
            add => _closedListeners.Add(value);
            remove => _closedListeners.Remove(value);
        }
        public event FailedToCloseHandler<TCP> FailedToClose
        {
            add => _failedToCloseListeners.Add(value);
            remove => _failedToCloseListeners.Remove(value);
        }
        
        private readonly References<PacketReceivedHandler<TCP>> _tcpPacketReceivedListeners;
        private readonly References<FailedToReceiveHandler<TCP>> _tcpFailedToReceiveListeners;
        private readonly References<FailedToSendHandler<TCP>> _tcpFailedToSendListeners;
        private readonly References<DisconnectedHandler<TCP>> _disconnectedListeners;
        private readonly References<FailedToDisconnectHandler<TCP>> _failedToDisconnectListeners;
        private readonly References<ClosedHandler<TCP>> _closedListeners;
        private readonly References<FailedToCloseHandler<TCP>> _failedToCloseListeners;

        private readonly ILogger<Server> _logger;
        private readonly TCP.Listener _tcpListener;
        private readonly UDP.Peer _udpPeer;

        public Server(ILogger<Server> logger, TCP.Listener tcpListener, UDP.Peer udpPeer)
        {
            _tcpPacketReceivedListeners = new References<PacketReceivedHandler<TCP>>();
            _tcpFailedToReceiveListeners = new References<FailedToReceiveHandler<TCP>>();
            _tcpFailedToSendListeners = new References<FailedToSendHandler<TCP>>();
            _disconnectedListeners = new References<DisconnectedHandler<TCP>>();
            _failedToDisconnectListeners = new References<FailedToDisconnectHandler<TCP>>();
            _closedListeners = new References<ClosedHandler<TCP>>();
            _failedToCloseListeners = new References<FailedToCloseHandler<TCP>>();

            _logger = logger;
            _tcpListener = tcpListener;
            _udpPeer = udpPeer;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation(string.Format(ServiceMessages.Starting, nameof(Server)));
            
            if (_tcpListener is null)
            {
                _logger.LogError(string.Format(ServerMessages.ListenerNotProvided, nameof(TCP)));

                return StopAsync(cancellationToken);
            }
            if (_udpPeer is null)
            {
                _logger.LogError(string.Format(ServerMessages.ListenerNotProvided, nameof(UDP)));

                return StopAsync(cancellationToken);
            }
            if (cancellationToken.IsCancellationRequested)
            {
                return StopAsync(cancellationToken);
            }

            _tcpListener.IncomingConnection += OnIncomingConnection;

            _logger.LogInformation(string.Format(ServiceMessages.Started, nameof(Server)));

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation(string.Format(ServiceMessages.Stopping, nameof(Server)));

            _tcpListener.IncomingConnection -= OnIncomingConnection;

            if (_tcpListener.IsRunning)
                _tcpListener.StopAsync(cancellationToken);
            if (_udpPeer.IsRunning)
                _udpPeer.StopAsync(cancellationToken);

            _logger.LogInformation(string.Format(ServiceMessages.Stopped, nameof(Server)));

            return Task.CompletedTask;
        }

        public void BeginSendTo(byte[] buffer, int length, ReadOnlyEndPoint endPoint)
            => _udpPeer.BeginSendTo(buffer, length, endPoint);

        private void OnIncomingConnection(TCP sender)
            => AddEventListeners(sender);

        private void AddEventListeners(TCP tcpConnection)
        {
            tcpConnection.PacketReceived += OnPacketReceived;
            tcpConnection.FailedToReceive += OnFailedToReceive;
            tcpConnection.FailedToSend += OnFailedToSend;
            tcpConnection.Disconnected += OnDisconnected;
            tcpConnection.FailedToDisconnect += OnFailedToDisconnect;
            tcpConnection.Closed += OnClosed;
            tcpConnection.FailedToClose += OnFailedToClose;
        }

        private void RemoveEventListeners(TCP tcpConnection)
        {
            tcpConnection.PacketReceived -= OnPacketReceived;
            tcpConnection.FailedToReceive -= OnFailedToReceive;
            tcpConnection.FailedToSend -= OnFailedToSend;
            tcpConnection.Disconnected -= OnDisconnected;
            tcpConnection.FailedToDisconnect -= OnFailedToDisconnect;
            tcpConnection.Closed -= OnClosed;
            tcpConnection.FailedToClose -= OnFailedToClose;
        }

        private void OnPacketReceived(TCP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
        {
            Entry<TCP> entry = new Entry<TCP>(sender, endPoint,  packet);

            _tcpPacketReceivedListeners.IfSome(OnSomePacketReceivedListeners, entry);
        }

        private void OnSomePacketReceivedListeners(PacketReceivedHandler<TCP> handler, Entry<TCP> context)
            => handler(context.Sender, context.EndPoint, context.Packet);

        private void OnFailedToReceive(TCP sender, Exception exception)
            => _tcpFailedToReceiveListeners.IfSome(OnSomeFailedToReceiveListeners, (sender, exception));

        private void OnSomeFailedToReceiveListeners(FailedToReceiveHandler<TCP> handler, (TCP Sender, Exception Exception) context)
            => handler(context.Sender, context.Exception);

        private void OnFailedToSend(TCP sender, Exception exception)
            => _tcpFailedToSendListeners.IfSome(OnSomeFailedToSendListeners, (sender, exception));

        private void OnSomeFailedToSendListeners(FailedToSendHandler<TCP> handler, (TCP Sender, Exception Exception) context)
            => handler(context.Sender, context.Exception);

        private void OnDisconnected(TCP sender)
            => _disconnectedListeners.IfSome(OnSomeDisconnectedListeners, sender);

        private void OnSomeDisconnectedListeners(DisconnectedHandler<TCP> handler, TCP sender)
            => handler(sender);

        private void OnFailedToDisconnect(TCP sender, Exception exception)
            => _failedToDisconnectListeners.IfSome(OnSomeFailedToDisconnectListeners, (sender, exception));

        private void OnSomeFailedToDisconnectListeners(FailedToDisconnectHandler<TCP> handler, (TCP Sender, Exception Exception) context)
            => handler(context.Sender, context.Exception);

        private void OnClosed(TCP sender)
        {
            RemoveEventListeners(sender);

            _closedListeners.IfSome(OnSomeClosedListeners, sender);
        }

        private void OnSomeClosedListeners(ClosedHandler<TCP> handler, TCP sender)
            => handler(sender);

        private void OnFailedToClose(TCP sender, Exception exception)
            => _failedToCloseListeners.IfSome(OnSomeFailedToCloseListeners, (sender, exception));

        private void OnSomeFailedToCloseListeners(FailedToCloseHandler<TCP> handler, (TCP Sender, Exception Exception) context)
            => handler(context.Sender, context.Exception);
    }
}
