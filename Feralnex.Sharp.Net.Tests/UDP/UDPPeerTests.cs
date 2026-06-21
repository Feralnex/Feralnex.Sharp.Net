using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Communication;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class UDPPeerTests
    {
        private static IHost CreateHost(UDP.Options options)
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddSingleton<IOptions<UDP.Options>>(new OptionsWrapper<UDP.Options>(options));
                    services.Configure<ByteOrderOptions>(context.Configuration.GetSection(nameof(ByteOrderOptions)));
                    services.AddSingleton<UDP.Peer>();
                    services.AddHostedService(sp => sp.GetRequiredService<UDP.Peer>());
                })
                .Build();
        }

        [Fact]
        public async Task StartAsync_WhenConfiguredWithValidPort_ShouldStartListening()
        {
            // Arrange
            UDP.Options options = new UDP.Options
            {
                Port = 4668,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            UDP.Peer peer = host.Services.GetRequiredService<UDP.Peer>();

            // Act
            await host.StartAsync();

            bool isRunning = peer.IsRunning;

            await host.StopAsync();

            // Assert
            Assert.True(isRunning);
        }

        [Fact]
        public async Task StartAndStopAsync_WhenPeerIsRunning_ShouldStopListening()
        {
            // Arrange
            UDP.Options options = new UDP.Options
            {
                Port = 4669,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            UDP.Peer peer = host.Services.GetRequiredService<UDP.Peer>();

            // Act
            await host.StartAsync();
            await host.StopAsync();

            // Assert
            Assert.False(peer.IsRunning);
        }

        [Fact]
        public async Task PacketReceived_WhenRemoteUDPSendsPacket_ShouldReceiveConnection()
        {
            // Arrange
            ushort port = 4670;
            UDP.Options options = new UDP.Options
            {
                Port = port,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            UDP.Peer peer = host.Services.GetRequiredService<UDP.Peer>();
            bool packetReceived = false;
            Exception? tryCreateUdpException = default;
            Exception? tryBindException = default;
            Exception? tryCreateEndPointException = default;
            Exception? tryCloseUdpException = default;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            void onPacketReceived(UDP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                packetReceived = true;
                semaphore.Release();
            }

            // Act
            await host.StartAsync();

            peer.PacketReceived += onPacketReceived;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? udp, out tryCreateUdpException);
            bool udpBound = udp!.TryBind(localEndPoint, out tryBindException);
            bool endPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? endPoint, out tryCreateEndPointException);
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];

            if (udpCreated && udpBound && endPointCreated && peer.IsRunning)
            {
                await udp.BeginSendTo(dataToSend, dataToSend.Length, endPoint!);

                semaphore.Wait(TimeSpan.FromSeconds(3));
            }

            peer.PacketReceived -= onPacketReceived;

            bool udpClosed = udp.TryClose(out tryCloseUdpException);

            await host.StopAsync();

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpBound);
            Assert.True(endPointCreated);
            Assert.True(packetReceived);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.NotNull(endPoint);
            Assert.Null(tryCreateUdpException);
            Assert.Null(tryBindException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCloseUdpException);
        }

        [Fact]
        public async Task PacketReceived_WhenRemoteUDPSendsByteToPeer_ShouldFirePacketReceived()
        {
            // Arrange
            ushort port = 4671;
            UDP.Options options = new UDP.Options
            {
                Port = port,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            UDP.Peer peer = host.Services.GetRequiredService<UDP.Peer>();
            bool packetReceived = false;
            Exception? tryCreateUdpException = default;
            Exception? tryBindException = default;
            Exception? tryCreateEndPointException = default;
            Exception? tryCloseUdpException = default;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            void onPacketReceived(UDP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                packetReceived = true;
                semaphore.Release();
            }

            // Act
            await host.StartAsync();

            peer.PacketReceived += onPacketReceived;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? udp, out tryCreateUdpException);
            bool udpBound = udp!.TryBind(localEndPoint, out tryBindException);
            bool endPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? endPoint, out tryCreateEndPointException);

            byte[] dataToSend = [sizeof(uint)];

            if (udpCreated && udpBound && endPointCreated && peer.IsRunning)
            {
                await udp.BeginSendTo(dataToSend, dataToSend.Length, endPoint!);

                semaphore.Wait(TimeSpan.FromSeconds(3));
            }

            peer.PacketReceived -= onPacketReceived;

            bool udpClosed = udp.TryClose(out tryCloseUdpException);

            await host.StopAsync();

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpBound);
            Assert.True(endPointCreated);
            Assert.True(packetReceived);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.NotNull(endPoint);
            Assert.Null(tryCreateUdpException);
            Assert.Null(tryBindException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCloseUdpException);
        }

        [Fact]
        public async Task FailedToSendAndFailedToReceive_WhenPeerStoppedWhileReceivingAndSendsAfterClose_ShouldFireEvents()
        {
            // Arrange
            ushort port = 4672;
            UDP.Options options = new UDP.Options
            {
                Port = port,
                BufferSize = 1024
            };
            using IHost host = CreateHost(options);
            UDP.Peer peer = host.Services.GetRequiredService<UDP.Peer>();
            bool failedToSend = false;
            bool failedToReceive = false;
            SemaphoreSlim sendSemaphore = new SemaphoreSlim(0);
            SemaphoreSlim receiveSemaphore = new SemaphoreSlim(0);
            void onFailedToSend(UDP sender, Exception exception)
            {
                failedToSend = true;
                sendSemaphore.Release();
            }
            void onFailedToReceive(UDP sender, Exception exception)
            {
                failedToReceive = true;
                receiveSemaphore.Release();
            }

            // Act
            await host.StartAsync();

            peer.FailedToSend += onFailedToSend;
            peer.FailedToReceive += onFailedToReceive;

            await host.StopAsync();

            byte[] dataToSend = [sizeof(uint)];
            IPv4EndPoint destinationEndPoint = new IPv4EndPoint(0);
            peer.BeginSendTo(dataToSend, dataToSend.Length, destinationEndPoint);

            sendSemaphore.Wait(TimeSpan.FromSeconds(3));
            receiveSemaphore.Wait(TimeSpan.FromSeconds(3));

            peer.FailedToSend -= onFailedToSend;
            peer.FailedToReceive -= onFailedToReceive;

            // Assert
            Assert.True(failedToSend);
            Assert.True(failedToReceive);
        }
    }
}
