using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Net.Communication;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Sockets;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class ServerTests
    {
        private static IHost CreateHost(ushort tcpPort, ushort udpPort)
        {
            return Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Configure ByteOrderOptions from app settings
                services.Configure<ByteOrderOptions>(context.Configuration.GetSection(nameof(ByteOrderOptions)));

                // Create in-memory configuration for TCP and UDP options
                var tcpConfig = new ConfigurationBuilder()
                    .AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["Port"] = tcpPort.ToString(),
                        ["PendingQueue"] = "1000",
                        ["BufferSize"] = "1024"
                    })
                    .Build();

                var udpConfig = new ConfigurationBuilder()
                    .AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["Port"] = udpPort.ToString(),
                        ["BufferSize"] = "1024"
                    })
                    .Build();

                // Bind from configuration
                services.Configure<TCP.Options>(tcpConfig);
                services.Configure<UDP.Options>(udpConfig);

                // Register services
                services.AddSingleton<TCP.Listener>();
                services.AddSingleton<UDP.Peer>();
                services.AddSingleton<Server>();
                services.AddHostedService(sp => sp.GetRequiredService<TCP.Listener>());
                services.AddHostedService(sp => sp.GetRequiredService<UDP.Peer>());
                services.AddHostedService(sp => sp.GetRequiredService<Server>());
            })
            .Build();
        }

        [Fact]
        public async Task StartAndStopAsync_WhenServerStartsAndStops_ShouldNotThrow()
        {
            // Arrange
            using IHost host = CreateHost(4675, 4676);
            Server server = host.Services.GetRequiredService<Server>();

            // Act
            await host.StartAsync();
            await host.StopAsync();

            // Assert — no exception means success
        }

        [Fact]
        public async Task IncomingConnection_WhenTCPClientConnects_ShouldFireIncomingConnection()
        {
            // Arrange
            ushort tcpPort = 4677;
            using IHost host = CreateHost(tcpPort, 4678);
            Server server = host.Services.GetRequiredService<Server>();
            bool incomingConnection = false;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            void onIncomingConnection(TCP sender)
            {
                incomingConnection = true;
                semaphore.Release();
            }

            // Act
            await host.StartAsync();

            server.IncomingConnection += onIncomingConnection;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool clientCreated = Client.TryCreate(Configuration.IPv4(SocketType.Stream), out Client? client, out Exception? tryCreateClientException);
            bool endpointCreated = IPv4EndPoint.TryCreate("127.0.0.1", tcpPort, out IPv4EndPoint? endPoint, out Exception? tryCreateEndPointException);
            bool clientBound = client!.TryBind(localEndPoint, out Exception? tryBindException);
            bool clientConnected = client.TryConnect(endPoint!, out Exception? tryConnectException);

            if (clientConnected)
                semaphore.Wait(TimeSpan.FromSeconds(3));

            server.IncomingConnection -= onIncomingConnection;

            bool clientClosed = client.TryClose(out Exception? tryCloseClientException);

            await host.StopAsync();

            // Assert
            Assert.True(clientCreated);
            Assert.True(endpointCreated);
            Assert.True(clientBound);
            Assert.True(incomingConnection);
            Assert.True(clientClosed);
            Assert.Null(tryCreateClientException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryBindException);
            Assert.Null(tryConnectException);
            Assert.Null(tryCloseClientException);
        }

        [Fact]
        public async Task TCPPacketReceived_WhenDataIsSentToAcceptedConnection_ShouldFireTCPPacketReceived()
        {
            // Arrange
            ushort tcpPort = 4679;
            using IHost host = CreateHost(tcpPort, 4680);
            Server server = host.Services.GetRequiredService<Server>();
            TCP? acceptedTcp = default;
            bool packetReceived = false;
            SemaphoreSlim connectionSemaphore = new SemaphoreSlim(0);
            SemaphoreSlim packetSemaphore = new SemaphoreSlim(0);
            void onIncomingConnection(TCP sender)
            {
                acceptedTcp = sender;
                _ = sender.BeginReceive();
                connectionSemaphore.Release();
            }
            void onTCPPacketReceived(TCP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                packetReceived = true;
                packetSemaphore.Release();
            }

            // Act
            await host.StartAsync();

            server.IncomingConnection += onIncomingConnection;
            server.TCPPacketReceived += onTCPPacketReceived;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? clientTcp, out Exception? tryCreateTcpException);
            bool endpointCreated = IPv4EndPoint.TryCreate("127.0.0.1", tcpPort, out IPv4EndPoint? endPoint, out Exception? tryCreateEndPointException);
            bool tcpBound = clientTcp!.TryBind(localEndPoint, out Exception? tryBindException);
            await clientTcp.BeginConnect(endPoint!);

            connectionSemaphore.Wait();

            int payloadValue = 42;
            int length = sizeof(int);
            int totalLength = length + sizeof(int);
            Packet packet = new Packet(totalLength);
            packet.Write(length, true);
            packet.Write(payloadValue, true);
            packet.Length = totalLength;

            await clientTcp.BeginSend(packet);

            packetSemaphore.Wait();

            server.IncomingConnection -= onIncomingConnection;
            server.TCPPacketReceived -= onTCPPacketReceived;

            bool tcpClosed = clientTcp.TryClose(out Exception? tryCloseTcpException);

            await host.StopAsync();

            // Assert
            Assert.True(tcpCreated);
            Assert.True(endpointCreated);
            Assert.True(tcpBound);
            Assert.True(packetReceived);
            Assert.True(tcpClosed);
            Assert.Null(tryCreateTcpException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseTcpException);
        }
        [Fact]
        public async Task Diconnected_WhenAcceptedTCPDisconnects_ShouldFireDiconnected()
        {
            ushort tcpPort = 4685;
            using IHost host = CreateHost(tcpPort, 4686);
            Server server = host.Services.GetRequiredService<Server>();
            TCP? acceptedTcp = default;
            bool disconnected = false;
            SemaphoreSlim connectionSemaphore = new SemaphoreSlim(0);
            SemaphoreSlim disconnectSemaphore = new SemaphoreSlim(0);
            void onIncomingConnection(TCP sender)
            {
                acceptedTcp = sender;
                _ = sender.BeginReceive();
                connectionSemaphore.Release();
            }
            void onDiconnected(TCP sender)
            {
                disconnected = true;
                disconnectSemaphore.Release();
            }

            await host.StartAsync();

            server.IncomingConnection += onIncomingConnection;
            server.Diconnected += onDiconnected;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? clientTcp, out Exception? tryCreateTcpException);
            bool endpointCreated = IPv4EndPoint.TryCreate("127.0.0.1", tcpPort, out IPv4EndPoint? endPoint, out Exception? tryCreateEndPointException);
            await clientTcp!.BeginConnect(endPoint!);

            connectionSemaphore.Wait();

            await acceptedTcp!.BeginDisconnect();

            disconnectSemaphore.Wait(TimeSpan.FromSeconds(3));

            server.IncomingConnection -= onIncomingConnection;
            server.Diconnected -= onDiconnected;

            bool clientClosed = clientTcp.TryClose(out Exception? tryCloseTcpException);

            await host.StopAsync();

            Assert.True(tcpCreated);
            Assert.True(endpointCreated);
            Assert.True(disconnected);
            Assert.True(clientClosed);
            Assert.Null(tryCreateTcpException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCloseTcpException);
        }


        [Fact]
        public async Task Closed_WhenAcceptedTCPIsClosed_ShouldFireClosed()
        {
            ushort tcpPort = 4695;
            using IHost host = CreateHost(tcpPort, 4696);
            Server server = host.Services.GetRequiredService<Server>();
            TCP? acceptedTcp = default;
            bool closed = false;
            SemaphoreSlim connectionSemaphore = new SemaphoreSlim(0);
            SemaphoreSlim closedSemaphore = new SemaphoreSlim(0);
            void onIncomingConnection(TCP sender)
            {
                acceptedTcp = sender;
                _ = sender.BeginReceive();
                connectionSemaphore.Release();
            }
            void onClosed(TCP sender)
            {
                closed = true;
                closedSemaphore.Release();
            }

            await host.StartAsync();

            server.IncomingConnection += onIncomingConnection;
            server.Closed += onClosed;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? clientTcp, out Exception? tryCreateTcpException);
            bool endpointCreated = IPv4EndPoint.TryCreate("127.0.0.1", tcpPort, out IPv4EndPoint? endPoint, out Exception? tryCreateEndPointException);
            await clientTcp!.BeginConnect(endPoint!);

            connectionSemaphore.Wait();

            acceptedTcp!.TryClose(out Exception? tryCloseAcceptedTcpException);

            closedSemaphore.Wait(TimeSpan.FromSeconds(3));

            server.IncomingConnection -= onIncomingConnection;
            server.Closed -= onClosed;

            bool clientClosed = clientTcp.TryClose(out Exception? tryCloseClientException);

            await host.StopAsync();

            Assert.True(tcpCreated);
            Assert.True(endpointCreated);
            Assert.True(closed);
            Assert.True(clientClosed);
            Assert.Null(tryCreateTcpException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCloseAcceptedTcpException);
            Assert.Null(tryCloseClientException);
        }

        [Fact]
        public async Task FailedToDisconnect_WhenDisconnectingDisconnectedTCP_ShouldFireFailedToDisconnect()
        {
            ushort tcpPort = 4697;
            using IHost host = CreateHost(tcpPort, 4698);
            Server server = host.Services.GetRequiredService<Server>();
            TCP? acceptedTcp = default;
            bool failedToDisconnect = false;
            SemaphoreSlim connectionSemaphore = new SemaphoreSlim(0);
            SemaphoreSlim failedSemaphore = new SemaphoreSlim(0);
            void onIncomingConnection(TCP sender)
            {
                acceptedTcp = sender;
                _ = sender.BeginReceive();
                connectionSemaphore.Release();
            }
            void onFailedToDisconnect(TCP sender, Exception exception)
            {
                failedToDisconnect = true;
                failedSemaphore.Release();
            }

            await host.StartAsync();

            server.IncomingConnection += onIncomingConnection;
            server.FailedToDisconnect += onFailedToDisconnect;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? clientTcp, out Exception? tryCreateTcpException);
            bool endpointCreated = IPv4EndPoint.TryCreate("127.0.0.1", tcpPort, out IPv4EndPoint? endPoint, out Exception? tryCreateEndPointException);
            await clientTcp!.BeginConnect(endPoint!);

            connectionSemaphore.Wait();

            await acceptedTcp!.BeginDisconnect();
            await acceptedTcp.BeginDisconnect();

            failedSemaphore.Wait(TimeSpan.FromSeconds(3));

            server.IncomingConnection -= onIncomingConnection;
            server.FailedToDisconnect -= onFailedToDisconnect;

            bool clientClosed = clientTcp.TryClose(out Exception? tryCloseTcpException);

            await host.StopAsync();

            Assert.True(tcpCreated);
            Assert.True(endpointCreated);
            Assert.True(failedToDisconnect);
            Assert.True(clientClosed);
            Assert.Null(tryCreateTcpException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCloseTcpException);
        }


        [Fact]
        public async Task UDPPacketReceived_WhenUDPMessageIsSentToPeer_ShouldFireUDPPacketReceived()
        {
            // Arrange
            ushort udpPort = 4681;
            using IHost host = CreateHost(4682, udpPort);
            Server server = host.Services.GetRequiredService<Server>();
            bool packetReceived = false;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            void onUDPPacketReceived(UDP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                packetReceived = true;
                semaphore.Release();
            }

            // Act
            await host.StartAsync();

            server.UDPPacketReceived += onUDPPacketReceived;

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? udp, out Exception? tryCreateUdpException);
            bool udpBound = udp!.TryBind(localEndPoint, out Exception? tryBindException);
            bool endpointCreated = IPv4EndPoint.TryCreate("127.0.0.1", udpPort, out IPv4EndPoint? endPoint, out Exception? tryCreateEndPointException);
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];

            if (udpCreated && udpBound && endpointCreated)
            {
                await udp.BeginSendTo(dataToSend, dataToSend.Length, endPoint!);
                semaphore.Wait(TimeSpan.FromSeconds(3));
            }

            server.UDPPacketReceived -= onUDPPacketReceived;

            bool udpClosed = udp.TryClose(out Exception? tryCloseUdpException);

            await host.StopAsync();

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpBound);
            Assert.True(endpointCreated);
            Assert.True(packetReceived);
            Assert.True(udpClosed);
            Assert.Null(tryCreateUdpException);
            Assert.Null(tryBindException);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCloseUdpException);
        }

        [Fact]
        public async Task UDPFailedToSend_WhenSendingAfterHostStopped_ShouldFireFailedToSend()
        {
            // Arrange
            ushort tcpPort = 4699;
            ushort udpPort = 4699;
            using IHost host = CreateHost(tcpPort, udpPort);
            Server server = host.Services.GetRequiredService<Server>();
            bool failedToSend = false;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            void onUDPFailedToSend(UDP sender, Exception exception)
            {
                failedToSend = true;
                semaphore.Release();
            }

            // Act
            await host.StartAsync();

            server.UDPFailedToSend += onUDPFailedToSend;

            await host.StopAsync();

            byte[] dataToSend = [sizeof(uint)];
            IPv4EndPoint destinationEndPoint = new IPv4EndPoint(0);
            server.BeginSendTo(dataToSend, dataToSend.Length, destinationEndPoint);

            semaphore.Wait(TimeSpan.FromSeconds(3));

            server.UDPFailedToSend -= onUDPFailedToSend;

            // Assert
            Assert.True(failedToSend);
        }

        [Fact]
        public async Task BeginSendTo_WhenSendingUDPMessage_ShouldSendDataToDestination()
        {
            // Arrange
            ushort tcpPort = 4683;
            ushort udpPort = 4684;
            using IHost host = CreateHost(tcpPort, udpPort);
            Server server = host.Services.GetRequiredService<Server>();
            bool packetReceived = false;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);

            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool receiverCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? receiver, out Exception? tryCreateReceiverException);
            bool receiverBound = receiver!.TryBind(localEndPoint, out Exception? tryBindReceiverException);
            bool receiverEndPointExtracted = receiver.TryGetLocalEndPoint(out ReadOnlyEndPoint? receiverEndPoint);
            ushort receiverPort = ((ReadOnlyIPv4EndPoint)receiverEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", receiverPort, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            void onPacketReceived(UDP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                packetReceived = true;
                semaphore.Release();
            }
            receiver.PacketReceived += onPacketReceived;
            _ = receiver.BeginReceiveFrom();

            // Act
            await host.StartAsync();

            byte[] dataToSend = [sizeof(uint)];
            server.BeginSendTo(dataToSend, dataToSend.Length, destinationEndPoint!);

            semaphore.Wait(TimeSpan.FromSeconds(3));

            receiver.PacketReceived -= onPacketReceived;

            bool receiverClosed = receiver.TryClose(out Exception? tryCloseReceiverException);

            await host.StopAsync();

            // Assert
            Assert.True(receiverCreated);
            Assert.True(receiverBound);
            Assert.True(receiverEndPointExtracted);
            Assert.True(destinationEndPointCreated);
            Assert.True(packetReceived);
            Assert.True(receiverClosed);
            Assert.Null(tryCreateReceiverException);
            Assert.Null(tryBindReceiverException);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCloseReceiverException);
        }
    }
}
