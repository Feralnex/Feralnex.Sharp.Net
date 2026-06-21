using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Localization;
using Feralnex.Sharp.Net.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Feralnex.Sharp.Net.Communication.Protocols
{
    partial class TCP
    {
        public class Listener : IHostedService
        {
            public event IncomingConnectionHandler<TCP> IncomingConnection
            {
                add => _incomingConnectionListeners.Add(value);
                remove => _incomingConnectionListeners.Remove(value);
            }

            private readonly References<IncomingConnectionHandler<TCP>> _incomingConnectionListeners;
            private readonly ILogger<TCP> _logger;
            private readonly Options _options;
            private readonly ByteOrderOptions _byteOrderOptions;
            private readonly Reference<Client.Listener> _listener;

            private Gate _isRunning;

            public bool IsRunning => _isRunning == Gate.Open;

            public Listener(ILogger<TCP> logger, IOptions<Options> options, IOptions<ByteOrderOptions> byteOrderOptions)
            {
                _incomingConnectionListeners = new References<IncomingConnectionHandler<TCP>>();
                _logger = logger;
                _options = options.Value;
                _byteOrderOptions = byteOrderOptions.Value;
                _listener = new Reference<Client.Listener>();
                _isRunning = Gate.Closed;
            }

            public Task StartAsync(CancellationToken cancellationToken)
            {
                _logger.LogInformation(string.Format(ServiceMessages.Starting, nameof(TCP) + nameof(Listener)));

                Configuration configuration = Configuration.IPv4(SocketType.Stream, ProtocolType.TCP);
                EndPoint endPoint = new IPv4EndPoint(_options.Port, IPv4EndPoint.Any);

                if (Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? exception))
                {
                    _listener.Set(listener!);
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

                var isListening = listener!.TryListen(_options.PendingQueue, out exception);
                if (!isListening)
                {
                    _logger.LogError(exception!.ToString());

                    return StopAsync(cancellationToken);
                }

                listener.BeginAccept(AcceptCallback, ErrorCallback);

                _isRunning = Gate.Open;

                _logger.LogInformation(string.Format(ServiceMessages.Started, nameof(TCP) + nameof(Listener)));

                return Task.CompletedTask;
            }

            public Task StopAsync(CancellationToken cancellationToken)
            {
                _logger.LogInformation(string.Format(ServiceMessages.Stopping, nameof(TCP) + nameof(Listener)));

                _isRunning = Gate.Closed;
                _listener.IfSome(CloseListener);

                _logger.LogInformation(string.Format(ServiceMessages.Stopped, nameof(TCP) + nameof(Listener)));

                return Task.CompletedTask;
            }

            private void AcceptCallback(Client.Listener listener, Client client)
            {
                if (client.TryGetRemoteEndPoint(out ReadOnlyEndPoint? endPoint))
                    _logger.LogInformation(string.Format(CommunicationMessages.IncommingConnection, endPoint));

                if (TryCreate(client, _options.BufferSize, _byteOrderOptions.InBigEndian, out TCP? tcp, out Exception? exception))
                {
                    _incomingConnectionListeners?.IfSome(OnSomeIncomingConnectionListeners, tcp!);
                }
                else
                {
                    _logger.LogError(exception!.ToString());

                    if (!client.TryClose(out exception))
                        _logger.LogError(exception!.ToString());
                }

                _isRunning.IfOpen(OnRunning, listener);
            }

            private void ErrorCallback(Socket socket, Exception exception)
                => _isRunning.IfOpen(OnRunning, exception);

            private void CloseListener(Client.Listener listener)
            {
                if (!listener.TryClose(out Exception? exception))
                    _logger.LogError(exception!.ToString());
            }

            private void OnSomeIncomingConnectionListeners(IncomingConnectionHandler<TCP> handler, TCP tcp)
                => handler(tcp);

            private void OnRunning(Exception exception)
            {
                _logger.LogError(exception.ToString());

                StopAsync(new CancellationToken());
            }

            private void OnRunning(Client.Listener listener)
                => listener.BeginAccept(AcceptCallback, ErrorCallback);
        }
    }
}
