using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Sockets;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class NodeTests
    {

        [Fact]
        public void TryCreate_WhenUsedIPv4ConfigurationWithSupportedSocketType_ShouldReturnTrueAndAssignNode()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);

            // Act
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);
            bool nodeClosed = node!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(nodeCreated);
            Assert.True(nodeClosed);
            Assert.NotNull(node);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryCreate_WhenUsedWithSupportedConfigurationOfSocketTypeAndProtocol_ShouldReturnTrueAndAssignNode()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream, ProtocolType.TCP);

            // Act
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);
            bool nodeClosed = node!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(nodeCreated);
            Assert.True(nodeClosed);
            Assert.NotNull(node);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryCreate_WhenUsedWithNotSupportedConfigurationOfSocketTypeAndProtocol_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream, ProtocolType.UDP);

            // Act
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);

            // Assert
            Assert.False(nodeCreated);
            Assert.Null(node);
            Assert.NotNull(tryCreateException);
        }

        [Fact]
        public void TryBind_WhenUsedWithoutEndPoint_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);

            // Act
            IPv4EndPoint bindEndPoint = new IPv4EndPoint();
            bool nodeBound = node!.TryBind(bindEndPoint, out Exception? tryBindException);
            bool nodeClosed = node!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(nodeCreated);
            Assert.True(nodeBound);
            Assert.True(nodeClosed);
            Assert.NotNull(node);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenUsedWithEndPoint_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            IPv4EndPoint endPoint = new IPv4EndPoint();
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateNodeException);

            // Act
            bool nodeBound = node!.TryBind(endPoint, out Exception? tryBindException);
            bool nodeClosed = node!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(nodeCreated);
            Assert.True(nodeBound);
            Assert.True(nodeClosed);
            Assert.NotNull(node);
            Assert.Null(tryCreateNodeException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TrySendToAndTryReceiveFrom_WhenRemoteNodeSentByteToLocalNode_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            bool localNodeCreated = Node.TryCreate(configuration, out Node? localNode, out Exception? tryCreateLocalNodeException);
            bool remoteNodeCreated = Node.TryCreate(configuration, out Node? remoteNode, out Exception? tryCreateRemoteNodeException);
            IPv4EndPoint remoteNodeLocalEndPoint = new IPv4EndPoint();
            byte dataToSend = sizeof(uint);
            byte dataReceived = default;

            // Act
            bool remoteNodeBound = remoteNode!.TryBind(remoteNodeLocalEndPoint, out Exception? tryBindException);
            bool remoteNodeLocalEndPointExtracted = remoteNode.TryGetLocalEndPoint(out ReadOnlyEndPoint? remoteNodeLocalEndPointFromBind);
            ReadOnlyIPv4EndPoint remoteIPv4EndPoint = (ReadOnlyIPv4EndPoint)remoteNodeLocalEndPointFromBind!;
            IPv4EndPoint remoteNodeEndPoint = new IPv4EndPoint(remoteIPv4EndPoint.Port, ReadOnlyIPv4EndPoint.Loopback);
            bool localNodeSent = localNode!.TrySendTo(dataToSend, 0, remoteNodeEndPoint, out Exception? trySendToException);
            bool remoteNodeReceived = remoteNode.TryReceiveFrom(ref dataReceived, 0, out ReadOnlyEndPoint? remoteEndPoint, out Exception? tryReceiveFromException);
            bool remoteNodeClosed = remoteNode!.TryClose(out Exception? tryCloseRemoteNodeException);
            bool localNodeClosed = localNode.TryClose(out Exception? tryCloseLocalNodeException);

            // Assert
            Assert.True(localNodeCreated);
            Assert.True(remoteNodeCreated);
            Assert.True(remoteNodeBound);
            Assert.True(remoteNodeLocalEndPointExtracted);
            Assert.True(localNodeSent);
            Assert.True(remoteNodeReceived);
            Assert.True(remoteNodeClosed);
            Assert.True(localNodeClosed);
            Assert.Equal(dataToSend, dataReceived);
            Assert.NotNull(localNode);
            Assert.NotNull(remoteNode);
            Assert.NotNull(remoteNodeEndPoint);
            Assert.NotNull(remoteEndPoint);
            Assert.Null(tryCreateLocalNodeException);
            Assert.Null(tryCreateRemoteNodeException);
            Assert.Null(tryBindException);
            Assert.Null(trySendToException);
            Assert.Null(tryReceiveFromException);
            Assert.Null(tryCloseRemoteNodeException);
            Assert.Null(tryCloseLocalNodeException);
        }

        [Fact]
        public void TrySend_WhenNodeTriesToSendByteToNonExistentNode_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte dataToSend = sizeof(uint);
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool localClientCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);

            // Act
            bool localNodeSent = node!.TrySendTo(dataToSend, 0, null!, out Exception? trySendToException);
            bool localClientClosed = node.TryClose(out Exception? tryCloseLocalClientException);

            // Assert
            Assert.True(localClientCreated);
            Assert.False(localNodeSent);
            Assert.True(localClientClosed);
            Assert.NotNull(node);
            Assert.Null(tryCreateException);
            Assert.NotNull(trySendToException);
            Assert.Null(tryCloseLocalClientException);
        }

        [Fact]
        public void TrySendToAndTryReceiveFrom_WhenRemoteNodeSentBytesToLocalNode_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            bool localNodeCreated = Node.TryCreate(configuration, out Node? localNode, out Exception? tryCreateLocalNodeException);
            bool remoteNodeCreated = Node.TryCreate(configuration, out Node? remoteNode, out Exception? tryCreateRemoteNodeException);
            IPv4EndPoint remoteNodeLocalEndPoint = new IPv4EndPoint();
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
            byte[] dataReceived = new byte[3];

            // Act
            bool remoteNodeBound = remoteNode!.TryBind(remoteNodeLocalEndPoint, out Exception? tryBindException);
            bool remoteNodeLocalEndPointExtracted = remoteNode.TryGetLocalEndPoint(out ReadOnlyEndPoint? remoteNodeLocalEndPointFromBind);
            ReadOnlyIPv4EndPoint remoteIPv4EndPoint = (ReadOnlyIPv4EndPoint)remoteNodeLocalEndPointFromBind!;
            IPv4EndPoint remoteNodeEndPoint = new IPv4EndPoint(remoteIPv4EndPoint.Port, ReadOnlyIPv4EndPoint.Loopback);
            bool localNodeSent = localNode!.TrySendTo(dataToSend, dataToSend.Length, 0, remoteNodeEndPoint, out int bytesSent, out Exception? trySendToException);
            bool remoteNodeReceived = remoteNode.TryReceiveFrom(dataReceived, dataReceived.Length, 0, out ReadOnlyEndPoint? remoteEndPoint, out int bytesReceived, out Exception? tryReceiveFromException);
            bool remoteNodeClosed = remoteNode!.TryClose(out Exception? tryCloseRemoteNodeException);
            bool localNodeClosed = localNode.TryClose(out Exception? tryCloseLocalNodeException);

            // Assert
            Assert.True(localNodeCreated);
            Assert.True(remoteNodeCreated);
            Assert.True(remoteNodeBound);
            Assert.True(remoteNodeLocalEndPointExtracted);
            Assert.True(localNodeSent);
            Assert.True(remoteNodeReceived);
            Assert.Equal(bytesSent, bytesReceived);
            Assert.Equal(dataToSend, dataReceived);
            Assert.True(remoteNodeClosed);
            Assert.True(localNodeClosed);
            Assert.NotNull(localNode);
            Assert.NotNull(remoteNode);
            Assert.NotNull(remoteNodeEndPoint);
            Assert.NotNull(remoteEndPoint);
            Assert.Null(tryCreateLocalNodeException);
            Assert.Null(tryCreateRemoteNodeException);
            Assert.Null(tryBindException);
            Assert.Null(trySendToException);
            Assert.Null(tryReceiveFromException);
            Assert.Null(tryCloseRemoteNodeException);
            Assert.Null(tryCloseLocalNodeException);
        }

        [Fact]
        public void TrySend_WhenNodeTriesToSendBytesToNonExistentNode_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
            Configuration configuration = Configuration.IPv4(SocketType.Stream);
            bool localNodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);

            // Act
            bool localNodeSent = node!.TrySendTo(dataToSend, dataToSend.Length, 0, null!, out int bytesSent, out Exception? trySendToException);
            bool localNodeClosed = node.TryClose(out Exception? tryCloseLocalClientException);

            // Assert
            Assert.True(localNodeCreated);
            Assert.False(localNodeSent);
            Assert.True(localNodeClosed);
            Assert.NotNull(node);
            Assert.Equal(default, bytesSent);
            Assert.Null(tryCreateException);
            Assert.NotNull(trySendToException);
            Assert.Null(tryCloseLocalClientException);
        }

        [Fact]
        public void TryGetLocalEndPoint_WhenNodeIsNotBound_ShouldReturnFalse()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);

            // Act
            bool endPointExtracted = node!.TryGetLocalEndPoint(out ReadOnlyEndPoint? endPoint);

            // Assert
            Assert.True(nodeCreated);
            Assert.False(endPointExtracted);
            Assert.Null(endPoint);
            Assert.Null(tryCreateException);

            bool nodeClosed = node.TryClose(out Exception? tryCloseException);
            Assert.True(nodeClosed);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryGetLocalEndPoint_WhenNodeIsBound_ShouldReturnTrue()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool nodeBound = node!.TryBind(localEndPoint, out Exception? tryBindException);

            // Act
            bool endPointExtracted = node.TryGetLocalEndPoint(out ReadOnlyEndPoint? endPoint);

            // Assert
            Assert.True(nodeCreated);
            Assert.True(nodeBound);
            Assert.True(endPointExtracted);
            Assert.NotNull(endPoint);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);

            bool nodeClosed = node.TryClose(out Exception? tryCloseException);
            Assert.True(nodeClosed);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryGetOption_WhenGettingSocketType_ShouldReturnDatagram()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);

            // Act
            bool optionGet = node!.TryGetOption(ProtocolType.Socket, SocketOption.Type, out int value, out int length, out Exception? tryGetOptionException);
            bool nodeClosed = node.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(nodeCreated);
            Assert.True(optionGet);
            Assert.Equal(2, value);
            Assert.Equal(sizeof(int), length);
            Assert.True(nodeClosed);
            Assert.NotNull(node);
            Assert.Null(tryCreateException);
            Assert.Null(tryGetOptionException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TrySetOption_WhenSettingSendBuffer_ShouldSucceed()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out Exception? tryCreateException);
            int bufferSize = 4096;

            // Act
            bool optionSet = node!.TrySetOption(ProtocolType.Socket, SocketOption.SndBuf, bufferSize, sizeof(int), out Exception? trySetOptionException);
            bool optionGet = node.TryGetOption(ProtocolType.Socket, SocketOption.SndBuf, out int value, out int length, out Exception? tryGetOptionException);
            bool nodeClosed = node.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(nodeCreated);
            Assert.True(optionSet);
            Assert.True(optionGet);
            Assert.True(value >= bufferSize);
            Assert.Equal(sizeof(int), length);
            Assert.True(nodeClosed);
            Assert.NotNull(node);
            Assert.Null(tryCreateException);
            Assert.Null(trySetOptionException);
            Assert.Null(tryGetOptionException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public async Task BeginSendToAndTryReceiveFrom_WhenRemoteNodeSentBytesToLocalNode_ShouldReturnTrue()
        {
            // Arrange
            Node? localNode = default;
            Node? remoteNode = default;
            Configuration configuration = Configuration.IPv4(SocketType.Datagram);
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
            byte[] dataReceived = new byte[3];
            bool localNodeSent = false;
            bool remoteNodeReceived = false;
            int bytesSent = default;
            int bytesReceived = default;
            ReadOnlyEndPoint? remoteEndPoint = default;
            IPv4EndPoint? localNodeDestinationEndPoint = default;
            IPv4EndPoint? remoteNodeDestinationEndPoint = default;
            Exception? trySendToException = default;
            Exception? tryReceiveFromException = default;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            void sendCallback(Socket socket, ReadOnlyEndPoint nodeEndPoint, byte[] buffer, int bytesTranferred)
            {
                ReadOnlyIPEndPoint? endPoint = nodeEndPoint as ReadOnlyIPEndPoint;

                localNodeSent = true;
                bytesSent = bytesTranferred;

                Assert.Equal(localNode, socket);
                Assert.Equal(remoteNodeDestinationEndPoint!.Address, endPoint!.Address);
                Assert.Equal(remoteNodeDestinationEndPoint.Port, endPoint.Port);
                Assert.Equal(dataToSend, buffer);
                Assert.Equal(buffer.Length, bytesTranferred);
            }
            void sendErrorCallback(Socket socket, Exception exception)
            {
                trySendToException = exception;

                Assert.Equal(localNode, socket);
            }
            void receiveCallback(Socket socket, ReadOnlyEndPoint nodeEndPoint, byte[] buffer, int bytesTranferred)
            {
                ReadOnlyIPEndPoint? endPoint = nodeEndPoint as ReadOnlyIPEndPoint;

                remoteNodeReceived = true;
                bytesReceived = bytesTranferred;
                remoteEndPoint = nodeEndPoint;

                Assert.Equal(remoteNode, socket);
                Assert.Equal(localNodeDestinationEndPoint!.Address, endPoint!.Address);
                Assert.Equal(localNodeDestinationEndPoint.Port, endPoint.Port);
                Assert.Equal(dataToSend, buffer);
                Assert.Equal(dataReceived, buffer);
                Assert.Equal(buffer.Length, bytesTranferred);

                semaphore.Release();
            }
            void receiveErrorCallback(Socket socket, Exception exception)
            {
                tryReceiveFromException = exception;

                Assert.Equal(localNode, socket);
            }

            // Act
            bool localNodeCreated = Node.TryCreate(configuration, out localNode, out Exception? tryCreateLocalNodeException);
            bool remoteNodeCreated = Node.TryCreate(configuration, out remoteNode, out Exception? tryCreateRemoteNodeException);
            IPv4EndPoint localBindEndPoint = new IPv4EndPoint();
            IPv4EndPoint remoteBindEndPoint = new IPv4EndPoint();
            bool localNodeBound = localNode!.TryBind(localBindEndPoint, out Exception? tryBindLocalNodeException);
            bool remoteNodeBound = remoteNode!.TryBind(remoteBindEndPoint, out Exception? tryBindRemoteNodeException);
            bool localEndPointExtracted = localNode.TryGetLocalEndPoint(out ReadOnlyEndPoint? localNodeEndPoint);
            ReadOnlyIPv4EndPoint localIPv4EndPoint = (ReadOnlyIPv4EndPoint)localNodeEndPoint!;
            localNodeDestinationEndPoint = new IPv4EndPoint(localIPv4EndPoint.Port, ReadOnlyIPv4EndPoint.Loopback);
            bool remoteEndPointExtracted = remoteNode.TryGetLocalEndPoint(out ReadOnlyEndPoint? remoteNodeEndPoint);
            ReadOnlyIPv4EndPoint remoteIPv4EndPoint = (ReadOnlyIPv4EndPoint)remoteNodeEndPoint!;
            remoteNodeDestinationEndPoint = new IPv4EndPoint(remoteIPv4EndPoint.Port, ReadOnlyIPv4EndPoint.Loopback);

            _ = remoteNode.BeginReceiveFrom(dataReceived, dataReceived.Length, 0, receiveCallback, receiveErrorCallback);
            await localNode!.BeginSendTo(dataToSend, dataToSend.Length, 0, remoteNodeDestinationEndPoint, sendCallback, sendErrorCallback);

            semaphore.Wait();

            bool remoteNodeClosed = remoteNode!.TryClose(out Exception? tryCloseRemoteNodeException);
            bool localNodeClosed = localNode.TryClose(out Exception? tryCloseLocalNodeException);

            // Assert
            Assert.True(localNodeCreated);
            Assert.True(remoteNodeCreated);
            Assert.True(localNodeBound);
            Assert.True(remoteNodeBound);
            Assert.True(localEndPointExtracted);
            Assert.True(remoteEndPointExtracted);
            Assert.True(localNodeSent);
            Assert.True(remoteNodeReceived);
            Assert.Equal(bytesSent, bytesReceived);
            Assert.Equal(dataToSend, dataReceived);
            Assert.True(remoteNodeClosed);
            Assert.True(localNodeClosed);
            Assert.NotNull(localNode);
            Assert.NotNull(remoteNode);
            Assert.NotNull(localNodeDestinationEndPoint);
            Assert.NotNull(remoteNodeDestinationEndPoint);
            Assert.NotNull(remoteEndPoint);
            Assert.Null(tryCreateLocalNodeException);
            Assert.Null(tryCreateRemoteNodeException);
            Assert.Null(tryBindLocalNodeException);
            Assert.Null(tryBindRemoteNodeException);
            Assert.Null(trySendToException);
            Assert.Null(tryReceiveFromException);
            Assert.Null(tryCloseRemoteNodeException);
            Assert.Null(tryCloseLocalNodeException);
        }
    }
}