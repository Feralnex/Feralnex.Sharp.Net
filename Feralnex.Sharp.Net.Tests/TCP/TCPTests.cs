using Feralnex.Sharp.Net.Communication;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.Configurations;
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
    public class TCPTests
    {
        [Fact]
        public void TryCreate_WhenUsedWithAddressFamilyOfIPv4_ShouldReturnTrueAndAssignTCP()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = true;

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out TCP? tcp, out Exception? tryCreateException);
            bool tcpClosed = tcp!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.True(tcpClosed);
            Assert.NotNull(tcp);
            Assert.False(tcp.IsConnected);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryCreate_WhenUsedWithAddressFamilyOfIPv6_ShouldReturnTrueAndAssignTCP()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = false;

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv6, bufferSize, inBigEndian, out TCP? tcp, out Exception? tryCreateException);
            bool tcpClosed = tcp!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.True(tcpClosed);
            Assert.NotNull(tcp);
            Assert.False(tcp.IsConnected);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryCreate_WhenUsedWithPreCreatedClient_ShouldReturnTrueAndAssignTCP()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateClientException);
            int bufferSize = 1024;
            bool inBigEndian = true;

            // Act
            bool tcpCreated = TCP.TryCreate(client!, bufferSize, inBigEndian, out TCP? tcp, out Exception? tryCreateTcpException);
            bool tcpClosed = tcp!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(tcpCreated);
            Assert.True(tcpClosed);
            Assert.NotNull(client);
            Assert.NotNull(tcp);
            Assert.False(tcp.IsConnected);
            Assert.Null(tryCreateClientException);
            Assert.Null(tryCreateTcpException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenUsedWithEndPoint_ShouldReturnTrue()
        {
            // Arrange
            IPv4EndPoint endPoint = new IPv4EndPoint();
            bool endPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", endPoint.Port, out IPv4EndPoint? ipv4EndPoint, out Exception? tryCreateEndPointException);
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateTcpException);

            // Act
            bool tcpBound = tcp!.TryBind(ipv4EndPoint!, out Exception? tryBindException);
            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(endPointCreated);
            Assert.True(tcpCreated);
            Assert.True(tcpBound);
            Assert.True(tcpClosed);
            Assert.NotNull(ipv4EndPoint);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateEndPointException);
            Assert.Null(tryCreateTcpException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenBindingSucceeds_ShouldFireBound()
        {
            // Arrange
            IPv4EndPoint endPoint = new IPv4EndPoint();
            bool boundEventFired = false;

            void onBound(TCP sender, ReadOnlyEndPoint localEndPoint)
            {
                boundEventFired = true;
            }

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateException);

            tcp!.Bound += onBound;

            bool tcpBound = tcp.TryBind(endPoint, out Exception? tryBindException);

            tcp.Bound -= onBound;

            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.True(tcpBound);
            Assert.True(boundEventFired);
            Assert.True(tcpClosed);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenBindingFails_ShouldFireFailedToBind()
        {
            // Arrange
            IPv4EndPoint endPoint = new IPv4EndPoint();
            bool failedToBindEventFired = false;
            void onFailedToBind(TCP sender, ReadOnlyEndPoint localEndPoint, Exception exception)
            {
                failedToBindEventFired = true;
            }

            // Act
            bool firstTcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? firstTcp, out Exception? tryCreateFirstTCPException);
            bool firstTcpBound = firstTcp!.TryBind(endPoint, out Exception? tryBindFirstException);
            bool localEndPointExtracted = firstTcp.TryGetLocalEndPoint(out ReadOnlyEndPoint? readOnlyLocalEndPoint);
            EndPoint localEndPoint = new EndPoint(readOnlyLocalEndPoint!);
            bool secondTcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? secondTcp, out Exception? tryCreateSecondTCPException);

            secondTcp!.FailedToBind += onFailedToBind;

            bool secondTcpBound = secondTcp.TryBind(localEndPoint!, out Exception? tryBindSecondException);

            secondTcp.FailedToBind -= onFailedToBind;

            bool firstTcpClosed = firstTcp.TryClose(out Exception? tryCloseFirstException);
            bool secondTcpClosed = secondTcp.TryClose(out Exception? tryCloseSecondException);

            // Assert
            Assert.True(firstTcpCreated);
            Assert.True(secondTcpCreated);
            Assert.True(localEndPointExtracted);
            Assert.False(secondTcpBound);
            Assert.True(failedToBindEventFired);
            Assert.True(firstTcpClosed);
            Assert.True(secondTcpClosed);
            Assert.NotNull(firstTcp);
            Assert.NotNull(secondTcp);
            Assert.NotNull(readOnlyLocalEndPoint);
            Assert.Null(tryCreateFirstTCPException);
            Assert.Null(tryCreateSecondTCPException);
            Assert.Null(tryBindFirstException);
            Assert.NotNull(tryBindSecondException);
            Assert.Null(tryCloseFirstException);
            Assert.Null(tryCloseSecondException);
        }

        [Fact]
        public void IsReceiving_AfterCreation_ShouldBeClosed()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = true;

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out TCP? tcp, out Exception? tryCreateException);
            bool tcpClosed = tcp!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.True(tcpClosed);
            Assert.NotNull(tcp);
            Assert.False(tcp.IsConnected);
            Assert.Equal(Gate.Closed, tcp.IsReceiving);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task BeginConnect_WhenSuccessfullyConnectedToListener_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool tcpConnected = false;
            ReadOnlyEndPoint connectedEndPoint = default!;
            Exception tryConnectException = default!;
            void connectedCallback(TCP sender, ReadOnlyEndPoint remoteEndPoint)
            {
                tcpConnected = true;
                connectedEndPoint = remoteEndPoint;
            }
            void connectErrorCallback(TCP sender, ReadOnlyEndPoint endPoint, Exception exception)
            {
                tryConnectException = exception;
            }
            SemaphoreSlim acceptSemaphore = new SemaphoreSlim(0);
            Client? acceptedClient = default;
            Exception? acceptException = default;
            void acceptCallback(Client.Listener l, Client remoteClient)
            {
                acceptedClient = remoteClient;
                acceptSemaphore.Release();
            }
            void errorCallback(Socket socket, Exception exception)
            {
                acceptException = exception;
                acceptSemaphore.Release();
            }
            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateException);
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            _ = listener.BeginAccept(acceptCallback, errorCallback);

            tcp!.Connected += connectedCallback;
            tcp.FailedToConnect += connectErrorCallback;

            await tcp.BeginConnect(destinationEndPoint!);
            await acceptSemaphore.WaitAsync(TimeSpan.FromSeconds(3));

            tcp.Connected -= connectedCallback;
            tcp.FailedToConnect -= connectErrorCallback;

            bool remoteClientClosed = acceptedClient!.TryClose(out Exception? tryCloseRemoteClientException);
            bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);
            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(tcpCreated);
            Assert.True(tcpConnected);
            Assert.True(tcpClosed);
            Assert.True(remoteClientClosed);
            Assert.True(listenerClosed);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(acceptedClient);
            Assert.NotNull(tcp);
            Assert.NotNull(connectedEndPoint);
            Assert.Null(acceptException);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
            Assert.Null(tryCloseException);
            Assert.Null(tryCloseRemoteClientException);
            Assert.Null(tryCloseListenerException);
        }

        [Fact]
        public async Task BeginConnect_WhenFailedToConnectToTheListener_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            Exception tryConnectException = default!;
            void connectErrorCallback(TCP sender, ReadOnlyEndPoint endPoint, Exception exception)
            {
                tryConnectException = exception;
            }

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateTCPException);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateClientException);
            client!.TryBind(localEndPoint, out Exception? exception);
            bool endPointExtracted = client.TryGetLocalEndPoint(out ReadOnlyEndPoint? targetEndPoint);

            tcp!.FailedToConnect += connectErrorCallback;

            await tcp.BeginConnect(targetEndPoint!);

            tcp.FailedToConnect -= connectErrorCallback;

            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.True(clientCreated);
            Assert.True(endPointExtracted);
            Assert.True(tcpClosed);
            Assert.NotNull(targetEndPoint);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateTCPException);
            Assert.Null(tryCreateClientException);
            Assert.NotNull(tryConnectException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task BeginSend_WhenTCPIsNotConnectedAndTriesToSendPacket_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Exception trySendException = default!;
            Packet packet = new Packet(sizeof(int));
            packet.Write(sizeof(int), true);
            packet.Length = sizeof(int);
            void onFailedToSend(TCP sender, Exception exception)
            {
                trySendException = exception;
            }

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateException);

            tcp!.FailedToSend += onFailedToSend;

            await tcp.BeginSend(packet);

            tcp.FailedToSend -= onFailedToSend;

            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.True(tcpClosed);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
            Assert.NotNull(trySendException);
        }

        [Fact]
        public async Task BeginReceive_WhenTCPIsNotConnectedAndTriesToReceive_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Exception tryReceiveException = default!;
            void onFailedToReceive(TCP sender, Exception exception)
            {
                tryReceiveException = exception;
            }

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateException);

            tcp!.FailedToReceive += onFailedToReceive;

            await tcp.BeginReceive();

            tcp.FailedToReceive -= onFailedToReceive;

            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.True(tcpClosed);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
            Assert.NotNull(tryReceiveException);
        }

        [Fact]
        public async Task BeginShutdown_WhenClientIsNotConnected_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Exception tryDisconnectException = default!;
            void onFailedToDisconnect(TCP sender, Exception exception)
            {
                tryDisconnectException = exception;
            }

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateException);

            tcp!.FailedToDisconnect += onFailedToDisconnect;

            bool disconnected = await tcp.BeginDisconnect();

            tcp.FailedToDisconnect -= onFailedToDisconnect;

            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(tcpCreated);
            Assert.False(disconnected);
            Assert.True(tcpClosed);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
            Assert.NotNull(tryDisconnectException);
        }

        [Fact]
        public async Task BeginSendAndBeginReceive_WhenRemoteTCPClientSentBytesToLocalTCPClient_ShouldReturnTrue()
        {
            // Arrange
            TCP? tcpClient = default;
            SemaphoreSlim packetProcessedSemaphore = new SemaphoreSlim(0);
            bool packetReceived = false;
            int receivedPacketLength = 0;
            ReadOnlyEndPoint receivedEndPoint = default!;
            Exception tryReceiveException = default!;
            void onPacketReceived(TCP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                packetReceived = true;
                receivedEndPoint = endPoint;
                receivedPacketLength = packet.Length;
                packetProcessedSemaphore.Release();
            }
            void onFailedToReceive(TCP sender, Exception exception)
            {
                tryReceiveException = exception;
                packetProcessedSemaphore.Release();
            }
            async Task onAccepted(Client.Listener listener, Client remoteClient)
            {
                // Arrange
                bool remoteTcpCreated = TCP.TryCreate(remoteClient, 1024, true, out TCP? remoteTcp, out Exception? tryCreateRemoteTcpException);
                int payloadValue = 42;
                int length = sizeof(int);
                int totalLength = length + sizeof(int);
                Packet packet = new Packet(totalLength);
                packet.Write(length, true);
                packet.Write(payloadValue, true);
                packet.Length = totalLength;

                // Act
                await remoteTcp!.BeginSend(packet);
                await packetProcessedSemaphore.WaitAsync(TimeSpan.FromSeconds(5));

                // Unsubscribe before closing
                tcpClient!.PacketReceived -= onPacketReceived;
                tcpClient.FailedToReceive -= onFailedToReceive;

                bool localClientClosed = tcpClient.TryClose(out Exception? tryCloseLocalClientException);
                bool remoteTcpClosed = remoteTcp.TryClose(out Exception? tryCloseRemoteTcpException);
                bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

                // Assert
                Assert.True(remoteTcpCreated);
                Assert.True(packetReceived);
                Assert.True(localClientClosed);
                Assert.True(remoteTcpClosed);
                Assert.True(listenerClosed);
                Assert.True(receivedPacketLength > 0);
                Assert.NotNull(receivedEndPoint);
                Assert.NotNull(tcpClient);
                Assert.NotNull(remoteTcp);
                Assert.NotNull(listener);
                Assert.Null(tryReceiveException);
                Assert.Null(tryCreateRemoteTcpException);
                Assert.Null(tryCloseLocalClientException);
                Assert.Null(tryCloseRemoteTcpException);
                Assert.Null(tryCloseListenerException);
            }

            // Act — subscribe to PacketReceived BEFORE BeginConnect (which calls BeginReceive)
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out tcpClient, out Exception? tryCreateException);

            tcpClient!.PacketReceived += onPacketReceived;
            tcpClient.FailedToReceive += onFailedToReceive;

            bool listenerCreated = Client.Listener.TryCreate(Configuration.IPv4(SocketType.Stream), out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);
            Task task = Task.Run(() => Accept(listener, onAccepted));

            await tcpClient.BeginConnect(destinationEndPoint!);
            await task;

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(tcpCreated);
            Assert.True(packetReceived);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(tcpClient);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
        }

        [Fact]
        public async Task BeginShutdown_WhenClientIsConnected_ShouldReturnTrue()
        {
            // Arrange
            Client? remoteClient = default;
            bool disconnected = false;
            Exception tryDisconnectException = default!;
            void onDisconnected(TCP sender)
            {
                disconnected = true;
            }
            SemaphoreSlim acceptSemaphore = new SemaphoreSlim(0);
            Exception? acceptException = default;
            void acceptCallback(Client.Listener l, Client acceptedClient)
            {
                remoteClient = acceptedClient;
                acceptSemaphore.Release();
            }
            void errorCallback(Socket socket, Exception exception)
            {
                acceptException = exception;
                acceptSemaphore.Release();
            }
            // Act
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, 1024, true, out TCP? tcp, out Exception? tryCreateException);
            bool listenerCreated = Client.Listener.TryCreate(Configuration.IPv4(SocketType.Stream), out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            _ = listener.BeginAccept(acceptCallback, errorCallback);

            await tcp!.BeginConnect(destinationEndPoint!);
            await acceptSemaphore.WaitAsync(TimeSpan.FromSeconds(3));

            tcp.Disconnected += onDisconnected;

            bool shutdownResult = await tcp.BeginDisconnect();

            tcp.Disconnected -= onDisconnected;

            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);
            bool remoteClientClosed = remoteClient!.TryClose(out Exception? tryCloseRemoteClientException);
            bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(tcpCreated);
            Assert.True(shutdownResult);
            Assert.True(disconnected);
            Assert.True(tcpClosed);
            Assert.True(listenerClosed);
            Assert.True(remoteClientClosed);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryDisconnectException);
            Assert.Null(acceptException);
        }

        [Fact]
        public void TryClose_WhenClosedSubscriptionAdded_ShouldFireClosed()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = true;
            bool closed = false;
            bool failedToClose = false;
            void onClosed(TCP sender)
            {
                closed = true;
            }
            void onFailedToClose(TCP sender, Exception exception)
            {
                failedToClose = true;
            }

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out TCP? tcp, out Exception? tryCreateException);

            tcp!.Closed += onClosed;
            tcp.FailedToClose += onFailedToClose;

            bool tcpClosed = tcp.TryClose(out Exception? tryCloseException);

            tcp.Closed -= onClosed;
            tcp.FailedToClose -= onFailedToClose;

            // Assert
            Assert.True(tcpCreated);
            Assert.True(tcpClosed);
            Assert.True(closed);
            Assert.False(failedToClose);
            Assert.False(tcp.IsConnected);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryClose_WhenFailedToCloseSubscriptionAddedAndCloseFails_ShouldFireFailedToClose()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = true;
            bool firstClosed = false;
            bool firstFailedToClose = false;
            bool secondClosed = false;
            bool secondFailedToClose = false;
            void onFirstClosed(TCP sender)
            {
                firstClosed = true;
            }
            void onFirstFailedToClose(TCP sender, Exception exception)
            {
                firstFailedToClose = true;
            }
            void onSecondClosed(TCP sender)
            {
                secondClosed = true;
            }
            void onSecondFailedToClose(TCP sender, Exception exception)
            {
                secondFailedToClose = true;
            }

            // Act
            bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out TCP? tcp, out Exception? tryCreateException);

            tcp!.Closed += onFirstClosed;
            tcp.FailedToClose += onFirstFailedToClose;

            bool firstTcpClosed = tcp.TryClose(out Exception? tryCloseFirstException);

            tcp.Closed -= onFirstClosed;
            tcp.FailedToClose -= onFirstFailedToClose;

            tcp.Closed += onSecondClosed;
            tcp.FailedToClose += onSecondFailedToClose;

            bool secondTcpClosed = tcp.TryClose(out Exception? tryCloseSecondException);

            tcp.Closed -= onSecondClosed;
            tcp.FailedToClose -= onSecondFailedToClose;

            // Assert
            Assert.True(tcpCreated);
            Assert.True(firstTcpClosed);
            Assert.False(secondTcpClosed);
            Assert.True(firstClosed);
            Assert.False(firstFailedToClose);
            Assert.False(secondClosed);
            Assert.True(secondFailedToClose);
            Assert.False(tcp.IsConnected);
            Assert.NotNull(tcp);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseFirstException);
            Assert.NotNull(tryCloseSecondException);
        }

        private static void Accept(Client.Listener listener, Action<Client.Listener, Client>? onAccepted)
        {
            bool listenerAccepted = listener.TryAccept(out Client? remoteClient, out Exception? tryAcceptException);

            onAccepted?.Invoke(listener, remoteClient!);

            Assert.True(listenerAccepted);
            Assert.NotNull(remoteClient);
            Assert.Null(tryAcceptException);
        }

        private static async Task Accept(Client.Listener listener, Func<Client.Listener, Client, Task>? onAccepted)
        {
            bool listenerAccepted = listener.TryAccept(out Client? remoteClient, out Exception? tryAcceptException);

            if (onAccepted is not null)
                await onAccepted.Invoke(listener, remoteClient!);

            Assert.True(listenerAccepted);
            Assert.NotNull(remoteClient);
            Assert.Null(tryAcceptException);
        }
    }
}

