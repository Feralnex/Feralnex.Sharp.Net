using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class TCPListenerTests
    {
        private static IHost CreateHost(TCP.Options options)
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddSingleton<IOptions<TCP.Options>>(new OptionsWrapper<TCP.Options>(options));
                    services.Configure<ByteOrderOptions>(context.Configuration.GetSection(nameof(ByteOrderOptions)));
                    services.AddSingleton<TCP.Listener>();
                    services.AddHostedService(sp => sp.GetRequiredService<TCP.Listener>());
                })
                .Build();
        }

        [Fact]
        public async Task StartAsync_WhenConfiguredWithValidPort_ShouldStartListening()
        {
            // Arrange
            TCP.Options options = new TCP.Options
            {
                Port = 4665,
                PendingQueue = 1000,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            TCP.Listener listener = host.Services.GetRequiredService<TCP.Listener>();

            // Act
            await host.StartAsync();

            bool isRunning = listener.IsRunning;

            await host.StopAsync();

            // Assert
            Assert.True(isRunning);
        }

        [Fact]
        public async Task StartAndStopAsync_WhenListenerIsRunning_ShouldStopListening()
        {
            // Arrange
            TCP.Options options = new TCP.Options
            {
                Port = 4666,
                PendingQueue = 1000,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            TCP.Listener listener = host.Services.GetRequiredService<TCP.Listener>();

            // Act
            await host.StartAsync();
            await host.StopAsync();

            // Assert
            Assert.False(listener.IsRunning);
        }

        [Fact]
        public async Task IncomingConnection_WhenClientConnects_ShouldReceiveConnection()
        {
            // Arrange
            ushort port = 4667;
            TCP.Options options = new TCP.Options
            {
                Port = port,
                PendingQueue = 1000,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            TCP.Listener listener = host.Services.GetRequiredService<TCP.Listener>();
            TCP? acceptedTcp = default;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            Exception? tryCreateClientException = default;
            Exception? tryCreateEndPointException = default;
            Exception? tryCloseAcceptedException = default;
            Exception? tryCloseClientException = default;
            void onIncomingConnection(TCP tcp)
            {
                acceptedTcp = tcp;
                semaphore.Release();
            }

            // Act
            await host.StartAsync();

            listener.IncomingConnection += onIncomingConnection;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool clientCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? clientTcp, out tryCreateClientException);
            bool endPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? endPoint, out tryCreateEndPointException);

            if (clientCreated && endPointCreated && listener.IsRunning)
            {
                await clientTcp!.BeginConnect(endPoint!);

                semaphore.Wait();
            }

            listener.IncomingConnection -= onIncomingConnection;

            bool acceptedTcpClosed = acceptedTcp?.TryClose(out tryCloseAcceptedException) ?? false;
            bool clientTcpClosed = clientTcp?.TryClose(out tryCloseClientException) ?? false;

            await host.StopAsync();

            // Assert
            Assert.True(clientCreated);
            Assert.True(endPointCreated);
            Assert.True(acceptedTcpClosed);
            Assert.True(clientTcpClosed);
            Assert.NotNull(acceptedTcp);
            Assert.NotNull(clientTcp);
            Assert.Null(tryCreateClientException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCloseAcceptedException);
            Assert.Null(tryCloseClientException);
        }
    }
}
