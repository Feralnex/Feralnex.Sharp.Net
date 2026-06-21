using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Localization;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Feralnex.Sharp.Net.Communication.Protocols
{
    partial class UDP
    {
        public class Peer : IHostedService
        {
            public event PacketReceivedHandler<UDP> PacketReceived
            {
                add => _packetReceivedListeners.Add(value);
                remove => _packetReceivedListeners.Remove(value);
            }
            public event FailedToReceiveHandler<UDP> FailedToReceive
            {
                add => _failedToReceiveListeners.Add(value);
                remove => _failedToReceiveListeners.Remove(value);
            }
            public event FailedToSendHandler<UDP> FailedToSend
            {
                add => _failedToSendListeners.Add(value);
                remove => _failedToSendListeners.Remove(value);
            }

            private readonly References<PacketReceivedHandler<UDP>> _packetReceivedListeners;
            private readonly References<FailedToReceiveHandler<UDP>> _failedToReceiveListeners;
            private readonly References<FailedToSendHandler<UDP>> _failedToSendListeners;

            private readonly ILogger<UDP> _logger;
            private readonly Options _options;
            private readonly ByteOrderOptions _byteOrderOptions;
            private readonly Reference<UDP> _peer;

            private Gate _isRunning;

            public bool IsRunning => _isRunning == Gate.Open;

            public Peer(ILogger<UDP> logger, IOptions<Options> options, IOptions<ByteOrderOptions> byteOrderOptions)
            {
                _packetReceivedListeners = new References<PacketReceivedHandler<UDP>>();
                _failedToReceiveListeners = new References<FailedToReceiveHandler<UDP>>();
                _failedToSendListeners = new References<FailedToSendHandler<UDP>>();

                _logger = logger;
                _options = options.Value;
                _byteOrderOptions = byteOrderOptions.Value;
                _peer = new Reference<UDP>();
                _isRunning = Gate.Closed;
            }

            public Task StartAsync(CancellationToken cancellationToken)
            {
                _logger.LogInformation(string.Format(ServiceMessages.Starting, nameof(UDP) + nameof(Peer)));

                Configuration configuration = Configuration.IPv4(SocketType.Datagram, ProtocolType.UDP);
                EndPoint endPoint = new IPv4EndPoint(_options.Port, IPv4EndPoint.Any);
                bool peerCreated = TryCreate(AddressFamily.IPv4,
                    _options.BufferSize,
                    _byteOrderOptions.InBigEndian,
                    _packetReceivedListeners,
                    _failedToReceiveListeners,
                    _failedToSendListeners,
                    out UDP? listener,
                    out Exception? exception);

                if (peerCreated)
                {
                    _peer.Set(listener!);
                }
                else
                {
                    _logger.LogError(exception!.ToString());

                    return StopAsync(cancellationToken);
                }

                if (!listener!.TryBind(endPoint, out exception))
                {
                    _logger.LogError(exception!.ToString());

                    return StopAsync(cancellationToken);
                }

                if (cancellationToken.IsCancellationRequested)
                    return StopAsync(cancellationToken);

                listener!.BeginReceiveFrom();

                _isRunning = Gate.Open;

                _logger.LogInformation(string.Format(ServiceMessages.Started, nameof(UDP) + nameof(Peer)));

                return Task.CompletedTask;
            }

            public Task StopAsync(CancellationToken cancellationToken)
            {
                _logger.LogInformation(string.Format(ServiceMessages.Stopping, nameof(UDP) + nameof(Peer)));

                _isRunning = Gate.Closed;
                _peer.IfSome(Close);

                _logger.LogInformation(string.Format(ServiceMessages.Stopped, nameof(UDP) + nameof(Peer)));

                return Task.CompletedTask;
            }

            public void BeginSendTo(byte[] buffer, int length, ReadOnlyEndPoint endPoint)
                => _peer.IfSome(BeginSendTo, (buffer, length, endPoint));

            private void BeginSendTo(UDP peer, (byte[] Buffer, int Length, ReadOnlyEndPoint EndPoint) context)
                => peer.BeginSendTo(context.Buffer, context.Length, context.EndPoint);

            private void Close(UDP peer)
            {
                if (!peer.Socket.TryClose(out Exception? exception))
                    _logger.LogError(exception!.ToString());
            }
        }
    }
}
