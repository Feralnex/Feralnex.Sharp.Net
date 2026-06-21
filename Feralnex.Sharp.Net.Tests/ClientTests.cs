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
    public class ClientTests
    {
        [Fact]
        public void TryCreate_WhenUsedWithSupportedConfigurationOfSocketType_ShouldReturnTrueAndAssignClient()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            bool clientClosed = client!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryCreate_WhenUsedWithSupportedConfigurationOfSocketTypeAndProtocol_ShouldReturnTrueAndAssignClient()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream, ProtocolType.TCP);

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            bool clientClosed = client!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryCreate_WhenUsedWithNotSupportedConfigurationOfSocketTypeAndProtocol_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream, ProtocolType.UDP);

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Assert
            Assert.False(clientCreated);
            Assert.Null(client);
            Assert.NotNull(tryCreateException);
        }

        [Fact]
        public void TryBind_WhenUsedWithoutEndPoint_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            IPv4EndPoint bindEndPoint = new IPv4EndPoint();
            bool clientBound = client!.TryBind(bindEndPoint, out Exception? tryBindException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(clientBound);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenUsedWithEndPoint_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint endPoint = new IPv4EndPoint();
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateClientException);

            // Act
            bool clientBound = client!.TryBind(endPoint!, out Exception? tryBindException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(clientBound);
            Assert.True(clientClosed);
            Assert.NotNull(endPoint);
            Assert.NotNull(client);
            Assert.Null(tryCreateClientException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task TryConnect_WhenSuccessfullyConnectedToListener_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool localClientCreated = Client.TryCreate(configuration, out Client? localClient, out Exception? tryCreateException);
            void onAccepted(Client.Listener listener, Client remoteClient)
            {
                // Arrange & Act
                bool localClientClosed = localClient!.TryClose(out Exception? tryCloseLocalClientException);
                bool remoteClientClosed = remoteClient!.TryClose(out Exception? tryCloseRemoteClientException);
                bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

                // Assert
                Assert.True(localClientClosed);
                Assert.True(remoteClientClosed);
                Assert.True(listenerClosed);
                Assert.NotNull(localClient);
                Assert.NotNull(remoteClient);
                Assert.NotNull(listener);
                Assert.Null(tryCloseLocalClientException);
                Assert.Null(tryCloseRemoteClientException);
                Assert.Null(tryCloseListenerException);
            }

            // Act
            // Fire
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint!, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);
            Task task = Task.Run(() => Accept(listener, onAccepted));
            bool localClientConnected = localClient!.TryConnect(destinationEndPoint!, out Exception? tryConnectException);

            await task;

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(localClientCreated);
            Assert.True(localClientConnected);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(localEndPoint);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(localClient);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
        }

        [Fact]
        public void TryConnect_WhenFailedToConnectToTheListener_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint listenerEndPoint = new IPv4EndPoint();
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            bool clientConnected = client!.TryConnect(listenerEndPoint!, out Exception? tryConnectException);
            bool clientClosed = client!.TryClose(out Exception? tryCloseClientException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientConnected);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.NotNull(listenerEndPoint);
            Assert.Null(tryCreateException);
            Assert.NotNull(tryConnectException);
            Assert.Null(tryCloseClientException);
        }

        [Fact]
        public async Task BeginConnect_WhenSuccessfullyConnectedToListener_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            Client? localClient = default;
            bool localClientConnected = default;
            ReadOnlyEndPoint endPoint = default!;
            Exception tryConnectException = default!;
            SemaphoreSlim acceptSemaphore = new SemaphoreSlim(0);
            Client? acceptedClient = default;
            Exception? acceptException = default;
            void connectedCallback(Socket socket, ReadOnlyEndPoint remoteEndPoint)
            {
                localClientConnected = true;
                endPoint = remoteEndPoint;
            }
            void connectErrorCallback(Socket socket, Exception exception)
            {
                tryConnectException = exception;
            }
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
            bool localClientCreated = Client.TryCreate(configuration, out localClient, out Exception? tryCreateException);
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            _ = listener.BeginAccept(acceptCallback, errorCallback);
            await localClient!.BeginConnect(destinationEndPoint!, connectedCallback, connectErrorCallback);
            await acceptSemaphore.WaitAsync(TimeSpan.FromSeconds(3));

            bool remoteClientClosed = acceptedClient!.TryClose(out Exception? tryCloseRemoteClientException);
            bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);
            bool localClientClosed = localClient.TryClose(out Exception? tryCloseLocalClientException);

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(localClientCreated);
            Assert.True(localClientConnected);
            Assert.True(localClientClosed);
            Assert.True(remoteClientClosed);
            Assert.True(listenerClosed);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(listener);
            Assert.NotNull(localClient);
            Assert.NotNull(acceptedClient);
            Assert.NotNull(endPoint);
            Assert.Null(acceptException);
            Assert.Null(tryCloseLocalClientException);
            Assert.Null(tryCloseRemoteClientException);
            Assert.Null(tryCloseListenerException);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
        }

        [Fact]
        public async Task BeginConnect_WhenFailedToConnectToTheListener_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool localClientConnected = default;
            ReadOnlyEndPoint? endPoint = default;
            Exception? tryConnectException = default;
            void connectedCallback(Socket socket, ReadOnlyEndPoint remoteEndPoint)
            {
                localClientConnected = true;
                endPoint = remoteEndPoint;
            }
            void connectErrorCallback(Socket socket, Exception exception)
            {
                tryConnectException = exception;
            }

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            bool anotherClientCreated = Client.TryCreate(configuration, out Client? anotherClient, out Exception? tryCreateAnotherClientException);
            anotherClient!.TryBind(localEndPoint, out Exception? bindException);
            bool endPointExtracted = anotherClient.TryGetLocalEndPoint(out ReadOnlyEndPoint? targetEndPoint);

            await client!.BeginConnect(targetEndPoint!, connectedCallback, connectErrorCallback);

            bool clientClosed = client!.TryClose(out Exception? tryCloseClientException);
            bool anotherClientClosed = anotherClient.TryClose(out Exception? tryCloseAnotherClientException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(anotherClientCreated);
            Assert.True(endPointExtracted);
            Assert.False(localClientConnected);
            Assert.True(clientClosed);
            Assert.True(anotherClientClosed);
            Assert.NotNull(client);
            Assert.NotNull(anotherClient);
            Assert.NotNull(targetEndPoint);
            Assert.Null(endPoint);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateAnotherClientException);
            Assert.NotNull(tryConnectException);
            Assert.Null(tryCloseClientException);
            Assert.Null(tryCloseAnotherClientException);
        }

        [Fact]
        public async Task TrySendAndTryReceive_WhenRemoteClientSentByteToLocalClient_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool localClientCreated = Client.TryCreate(configuration, out Client? localClient, out Exception? tryCreateException);
            void onAccepted(Client.Listener listener, Client remoteClient)
            {
                // Arrange
                byte dataToSend = sizeof(uint);
                byte dataReceived = default;

                // Act
                bool remoteClientSent = remoteClient.TrySend(dataToSend, 0, out Exception? trySendException);
                bool localClientReceived = localClient!.TryReceive(ref dataReceived, 0, out Exception? tryReceiveException);
                bool localClientClosed = localClient.TryClose(out Exception? tryCloseLocalClientException);
                bool remoteClientClosed = remoteClient!.TryClose(out Exception? tryCloseRemoteClientException);
                bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

                // Assert
                Assert.True(remoteClientSent);
                Assert.True(localClientReceived);
                Assert.True(localClientClosed);
                Assert.True(remoteClientClosed);
                Assert.True(listenerClosed);
                Assert.Equal(dataToSend, dataReceived);
                Assert.NotNull(localClient);
                Assert.NotNull(remoteClient);
                Assert.NotNull(listener);
                Assert.Null(trySendException);
                Assert.Null(tryReceiveException);
                Assert.Null(tryCloseLocalClientException);
                Assert.Null(tryCloseRemoteClientException);
                Assert.Null(tryCloseListenerException);
            }

            // Act
            // Fire
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            Task task = Task.Run(() => Accept(listener, onAccepted));

            bool localClientConnected = localClient!.TryConnect(destinationEndPoint!, out Exception? tryConnectException);
            await task;

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(localClientCreated);
            Assert.True(localClientConnected);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(localClient);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
        }

        [Fact]
        public void TrySend_WhenClientIsNotConnectedToRemoteClientAndTriesToSendByte_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte dataToSend = sizeof(uint);
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            bool clientSent = client!.TrySend(dataToSend, 0, out Exception? trySendException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientSent);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(trySendException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryReceive_WhenClientIsNotConnectedToRemoteClientAndTriesToReceiveByte_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte dataReceived = default;
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            bool clientReceived = client!.TryReceive(ref dataReceived, 0, out Exception? tryReceiveException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientReceived);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(tryReceiveException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task TrySendAndTryReceive_WhenRemoteClientSentBytesToLocalClient_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            void onAccepted(Client.Listener listener, Client remoteClient)
            {
                // Arrange
                byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
                byte[] dataReceived = new byte[3];

                // Act
                bool remoteClientSent = remoteClient.TrySend(dataToSend, dataToSend.Length, 0, out int bytesSent, out Exception? trySendException);
                bool localClientReceived = client!.TryReceive(dataReceived, dataReceived.Length, 0, out int bytesReceived, out Exception? tryReceiveException);
                bool localClientClosed = client.TryClose(out Exception? tryCloseLocalClientException);
                bool remoteClientClosed = remoteClient!.TryClose(out Exception? tryCloseRemoteClientException);
                bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

                // Assert
                Assert.True(remoteClientSent);
                Assert.True(localClientReceived);
                Assert.True(localClientClosed);
                Assert.True(remoteClientClosed);
                Assert.True(listenerClosed);
                Assert.Equal(bytesSent, bytesReceived);
                Assert.Equal(dataToSend, dataReceived);
                Assert.NotNull(client);
                Assert.NotNull(remoteClient);
                Assert.NotNull(listener);
                Assert.Null(trySendException);
                Assert.Null(tryReceiveException);
                Assert.Null(tryCloseLocalClientException);
                Assert.Null(tryCloseRemoteClientException);
                Assert.Null(tryCloseListenerException);
            }

            // Act
            // Fire
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            Task task = Task.Run(() => Accept(listener, onAccepted));

            bool clientConnected = client!.TryConnect(destinationEndPoint!, out Exception? tryConnectException);
            await task;

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(clientCreated);
            Assert.True(clientConnected);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(client);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
        }

        [Fact]
        public void TrySend_WhenClientIsNotConnectedToRemoteClientAndTriesToSendBytes_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            bool clientSent = client!.TrySend(dataToSend, dataToSend.Length, 0, out int bytesSent, out Exception? trySendException);
            bool clientClosed = client.TryClose(out Exception? tryCloseClientException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientSent);
            Assert.True(clientClosed);
            Assert.Equal(default, bytesSent);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(trySendException);
            Assert.Null(tryCloseClientException);
        }

        [Fact]
        public void TryReceive_WhenClientIsNotConnectedToRemoteClientAndTriesToReceiveBytes_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte[] dataReceived = new byte[3];
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            bool clientReceived = client!.TryReceive(dataReceived, dataReceived.Length, 0, out int bytesReceived, out Exception? tryReceiveException);
            bool clientClosed = client.TryClose(out Exception? tryCloseClientException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientReceived);
            Assert.True(clientClosed);
            Assert.Equal(default, bytesReceived);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(tryReceiveException);
            Assert.Null(tryCloseClientException);
        }

        [Fact]
        public async Task BeginSendAndBeginReceive_WhenRemoteClientSentBytesToLocalClient_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            Client? client = default;
            bool remoteClientSent = false;
            bool localClientReceived = false;
            int bytesSent = 0;
            int bytesReceived = 0;
            Exception trySendException = default!;
            Exception tryReceiveException = default!;
            void sendCallback(Socket socket, ReadOnlyEndPoint clientEndPoint, byte[] buffer, int bytesTranferred)
            {
                remoteClientSent = true;
                bytesSent = bytesTranferred;
            }
            void receiveCallback(Socket socket, ReadOnlyEndPoint clientEndPoint, byte[] buffer, int bytesTranferred)
            {
                localClientReceived = true;
                bytesReceived = bytesTranferred;
            }
            void sendErrorCallback(Socket socket, Exception exception)
            {
                trySendException = exception;
            }
            void receiveErrorCallback(Socket socket, Exception exception)
            {
                tryReceiveException = exception;
            }
            async Task onAccepted(Client.Listener listener, Client remoteClient)
            {
                // Arrange
                byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
                byte[] dataReceived = new byte[3];

                // Act
                await remoteClient.BeginSend(dataToSend, dataToSend.Length, 0, sendCallback, sendErrorCallback);
                await client!.BeginReceive(dataReceived, dataReceived.Length, 0, receiveCallback, receiveErrorCallback);
                
                bool remoteClientClosed = remoteClient!.TryClose(out Exception? tryCloseRemoteClientException);
                bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

                // Assert
                Assert.True(remoteClientSent);
                Assert.True(localClientReceived);
                Assert.True(remoteClientClosed);
                Assert.True(listenerClosed);
                Assert.Equal(bytesSent, bytesReceived);
                Assert.Equal(dataToSend, dataReceived);
                Assert.NotNull(client);
                Assert.NotNull(remoteClient);
                Assert.NotNull(listener);
                Assert.Null(trySendException);
                Assert.Null(tryReceiveException);
                Assert.Null(tryCloseRemoteClientException);
                Assert.Null(tryCloseListenerException);
            }

            // Act
            bool clientCreated = Client.TryCreate(configuration, out client, out Exception? tryCreateException);

            // Fire
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);
            Task task = Task.Run(() => Accept(listener, onAccepted));
            bool clientConnected = client!.TryConnect(destinationEndPoint!, out Exception? tryConnectException);
            await task;

            bool localClientClosed = client.TryClose(out Exception? tryCloseLocalClientException);

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(clientCreated);
            Assert.True(destinationEndPointCreated);
            Assert.True(clientConnected);
            Assert.True(localClientClosed);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(listener);
            Assert.NotNull(client);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
            Assert.Null(tryCloseLocalClientException);
        }

        [Fact]
        public async Task BeginSend_WhenClientIsNotConnectedToRemoteClientAndTriesToSendBytes_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
            bool clientSent = false;
            int bytesSent = default;
            Exception trySendException = default!;
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            void sendCallback(Socket socket, ReadOnlyEndPoint clientEndPoint, byte[] buffer, int bytesTranferred)
            {
                clientSent = true;
                bytesSent = bytesTranferred;
            }
            void sendErrorCallback(Socket socket, Exception exception)
            {
                trySendException = exception;
            }

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            await client!.BeginSend(dataToSend, dataToSend.Length, 0, sendCallback, sendErrorCallback);
            bool clientClosed = client.TryClose(out Exception? tryCloseClientException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientSent);
            Assert.True(clientClosed);
            Assert.Equal(default, bytesSent);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(trySendException);
            Assert.Null(tryCloseClientException);
        }

        [Fact]
        public async Task BeginReceive_WhenClientIsNotConnectedToRemoteClientAndTriesToReceiveBytes_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte[] dataReceived = new byte[3];
            bool clientReceived = false;
            int bytesReceived = default;
            Exception tryReceiveException = default!;
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            void receiveCallback(Socket socket, ReadOnlyEndPoint clientEndPoint, byte[] buffer, int bytesTranferred)
            {
                clientReceived = true;
                bytesReceived = bytesTranferred;
            }
            void receiveErrorCallback(Socket socket, Exception exception)
            {
                tryReceiveException = exception;
            }

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            await client!.BeginReceive(dataReceived, dataReceived.Length, 0, receiveCallback, receiveErrorCallback);
            bool clientClosed = client.TryClose(out Exception? tryCloseClientException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientReceived);
            Assert.True(clientClosed);
            Assert.Equal(default, bytesReceived);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(tryReceiveException);
            Assert.Null(tryCloseClientException);
        }

        [Fact]
        public void TryShutdown_WhenClientIsNotConnected_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            bool clientShutdown = client!.TryShutdown(out Exception? tryShutdownException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientShutdown);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(tryShutdownException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task TryShutdown_WhenClientIsConnected_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            void onAccepted(Client.Listener listener, Client remoteClient)
            {
                bool remoteClientClosed = remoteClient.TryClose(out Exception? tryCloseRemoteClientException);
                bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

                Assert.True(remoteClientClosed);
                Assert.True(listenerClosed);
                Assert.Null(tryCloseRemoteClientException);
                Assert.Null(tryCloseListenerException);
            }

            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            Task task = Task.Run(() => Accept(listener, onAccepted));

            bool clientConnected = client!.TryConnect(destinationEndPoint!, out Exception? tryConnectException);
            bool clientShutdown = client.TryShutdown(out Exception? tryShutdownException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            await task;

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(clientCreated);
            Assert.True(clientConnected);
            Assert.True(clientShutdown);
            Assert.True(clientClosed);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(client);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
            Assert.Null(tryShutdownException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task BeginShutdown_WhenClientIsNotConnected_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            bool clientShutdown = false;
            Exception tryShutdownException = default!;
            void shutdownCallback(Client disconnectedClient)
            {
                clientShutdown = true;
            }
            void shutdownErrorCallback(Socket socket, Exception exception)
            {
                tryShutdownException = exception;
            }

            // Act
            bool clientCreated = Client.TryCreate(Configuration.IPv4(SocketType.Stream), out Client? client, out Exception? tryCreateException);
            await client!.BeginShutdown(shutdownCallback, shutdownErrorCallback);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.False(clientShutdown);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.NotNull(tryShutdownException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task BeginShutdown_WhenClientIsConnected_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            Client? acceptedRemoteClient = default;
            Client.Listener? acceptedListener = default;
            bool clientConnected = false;
            bool clientShutdown = false;
            Exception tryConnectException = default!;
            Exception tryShutdownException = default!;
            SemaphoreSlim acceptSemaphore = new SemaphoreSlim(0);
            Exception? acceptException = default;
            void connectedCallback(Socket socket, ReadOnlyEndPoint remoteEndPoint)
            {
                clientConnected = true;
            }
            void connectErrorCallback(Socket socket, Exception exception)
            {
                tryConnectException = exception;
            }
            void shutdownCallback(Client disconnectedClient)
            {
                clientShutdown = true;
            }
            void shutdownErrorCallback(Socket socket, Exception exception)
            {
                tryShutdownException = exception;
            }
            void acceptCallback(Client.Listener l, Client remoteClient)
            {
                acceptedRemoteClient = remoteClient;
                acceptedListener = l;
                acceptSemaphore.Release();
            }
            void errorCallback(Socket socket, Exception exception)
            {
                acceptException = exception;
                acceptSemaphore.Release();
            }
            // Act
            bool clientCreated = Client.TryCreate(configuration, out Client? localClient, out Exception? tryCreateException);
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateListenerException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            _ = listener.BeginAccept(acceptCallback, errorCallback);
            await localClient!.BeginConnect(destinationEndPoint!, connectedCallback, connectErrorCallback);
            await localClient.BeginShutdown(shutdownCallback, shutdownErrorCallback);
            await acceptSemaphore.WaitAsync(TimeSpan.FromSeconds(3));

            bool localClientClosed = localClient.TryClose(out Exception? tryCloseLocalClientException);
            bool remoteClientClosed = acceptedRemoteClient!.TryClose(out Exception? tryCloseRemoteClientException);
            bool listenerClosed = acceptedListener!.TryClose(out Exception? tryCloseListenerException);

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(endPointExtracted);
            Assert.True(clientCreated);
            Assert.True(clientConnected);
            Assert.True(clientShutdown);
            Assert.True(localClientClosed);
            Assert.True(remoteClientClosed);
            Assert.True(listenerClosed);
            Assert.True(destinationEndPointCreated);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(localClient);
            Assert.NotNull(acceptedRemoteClient);
            Assert.NotNull(acceptedListener);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateException);
            Assert.Null(tryCreateListenerException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryConnectException);
            Assert.Null(acceptException);
            Assert.Null(tryCloseLocalClientException);
            Assert.Null(tryCloseRemoteClientException);
            Assert.Null(tryCloseListenerException);
            Assert.Null(tryShutdownException);
        }

        [Fact]
        public void TryGetLocalEndPoint_WhenClientIsNotBound_ShouldReturnFalse()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            bool endPointExtracted = client!.TryGetLocalEndPoint(out ReadOnlyEndPoint? endPoint);

            // Assert
            Assert.True(clientCreated);
            Assert.False(endPointExtracted);
            Assert.Null(endPoint);
            Assert.Null(tryCreateException);

            bool clientClosed = client.TryClose(out Exception? tryCloseException);
            Assert.True(clientClosed);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryGetLocalEndPoint_WhenClientIsBound_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool clientBound = client!.TryBind(localEndPoint, out Exception? tryBindException);

            // Act
            bool endPointExtracted = client.TryGetLocalEndPoint(out ReadOnlyEndPoint? endPoint);

            // Assert
            Assert.True(clientCreated);
            Assert.True(clientBound);
            Assert.True(endPointExtracted);
            Assert.NotNull(endPoint);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);

            bool clientClosed = client.TryClose(out Exception? tryCloseException);
            Assert.True(clientClosed);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryGetOption_WhenGettingSocketType_ShouldReturnStream()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);

            // Act
            bool optionGet = client!.TryGetOption(ProtocolType.Socket, SocketOption.Type, out int value, out int length, out Exception? tryGetOptionException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(optionGet);
            Assert.Equal(1, value);
            Assert.Equal(sizeof(int), length);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.Null(tryGetOptionException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TrySetOption_WhenSettingReceiveBuffer_ShouldSucceed()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateException);
            int bufferSize = 8192;

            // Act
            bool optionSet = client!.TrySetOption(ProtocolType.Socket, SocketOption.RcvBuf, bufferSize, sizeof(int), out Exception? trySetOptionException);
            bool optionGet = client.TryGetOption(ProtocolType.Socket, SocketOption.RcvBuf, out int value, out int length, out Exception? tryGetOptionException);
            bool clientClosed = client.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(clientCreated);
            Assert.True(optionSet);
            Assert.True(optionGet);
            Assert.True(value >= bufferSize);
            Assert.Equal(sizeof(int), length);
            Assert.True(clientClosed);
            Assert.NotNull(client);
            Assert.Null(tryCreateException);
            Assert.Null(trySetOptionException);
            Assert.Null(tryGetOptionException);
            Assert.Null(tryCloseException);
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