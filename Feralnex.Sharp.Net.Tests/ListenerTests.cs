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
    public class ListenerTests
    {
        [Fact]
        public async Task BeginAccept_WhenClientConnects_ShouldTriggerAcceptCallback()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool acceptCompleted = false;
            Client? acceptedClient = default;
            Exception? acceptError = default;
            bool clientConnected = false;
            Exception? tryConnectException = default;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);

            void onAccept(Client.Listener sourceListener, Client client)
            {
                acceptCompleted = true;
                acceptedClient = client;

                semaphore.Release();
            }
            void onError(Socket socket, Exception exception)
            {
                acceptError = exception;

                semaphore.Release();
            }
            void connectedCallback(Socket socket, ReadOnlyEndPoint remoteEndPoint)
            {
                clientConnected = true;
            }
            void connectErrorCallback(Socket socket, Exception exception)
            {
                tryConnectException = exception;
            }

            // Act
            bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out Exception? tryCreateException);
            bool listenerBound = listener!.TryBind(localEndPoint, out Exception? tryBindException);
            bool listenerListening = listener.TryListen(1000, out Exception? tryListenException);
            bool endPointExtracted = listener.TryGetLocalEndPoint(out ReadOnlyEndPoint? listenerEndPoint);
            ushort port = ((ReadOnlyIPv4EndPoint)listenerEndPoint!).Port;

            _ = listener.BeginAccept(onAccept, onError);

            bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? tryCreateClientException);
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);
            await client!.BeginConnect(destinationEndPoint!, connectedCallback, connectErrorCallback);

            semaphore.Wait();

            bool clientClosed = client.TryClose(out Exception? tryCloseClientException);
            bool acceptedClientClosed = acceptedClient!.TryClose(out Exception? tryCloseAcceptedException);
            bool listenerClosed = listener.TryClose(out Exception? tryCloseListenerException);

            // Assert
            Assert.True(listenerCreated);
            Assert.True(listenerBound);
            Assert.True(listenerListening);
            Assert.True(clientCreated);
            Assert.True(destinationEndPointCreated);
            Assert.True(clientConnected);
            Assert.True(acceptCompleted);
            Assert.True(clientClosed);
            Assert.True(acceptedClientClosed);
            Assert.True(listenerClosed);
            Assert.NotNull(listener);
            Assert.NotNull(destinationEndPoint);
            Assert.NotNull(acceptedClient);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);
            Assert.Null(tryListenException);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryCreateClientException);
            Assert.Null(tryConnectException);
            Assert.Null(acceptError);
            Assert.Null(tryCloseClientException);
            Assert.Null(tryCloseAcceptedException);
            Assert.Null(tryCloseListenerException);
        }
    }
}


