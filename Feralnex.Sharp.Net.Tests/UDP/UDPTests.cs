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
    public class UDPTests
    {
        [Fact]
        public void TryCreate_WhenUsedWithAddressFamilyOfIPv4_ShouldReturnTrueAndAssignUDP()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = true;

            // Act
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out UDP? udp, out Exception? tryCreateException);
            bool udpClosed = udp!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.Equal(Gate.Closed, udp.IsReceiving);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryCreate_WhenUsedWithAddressFamilyOfIPv6_ShouldReturnTrueAndAssignUDP()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = false;

            // Act
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv6, bufferSize, inBigEndian, out UDP? udp, out Exception? tryCreateException);
            bool udpClosed = udp!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.Equal(Gate.Closed, udp.IsReceiving);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenUsedWithEndPoint_ShouldReturnTrue()
        {
            // Arrange
            IPv4EndPoint localEndPoint = new IPv4EndPoint();

            // Act
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? udp, out Exception? tryCreateException);
            bool udpBound = udp!.TryBind(localEndPoint, out Exception? tryBindException);
            bool udpClosed = udp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpBound);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenBindingSucceeds_ShouldFireBound()
        {
            // Arrange
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool boundEventFired = false;

            void onBound(UDP sender, ReadOnlyEndPoint endPoint)
            {
                boundEventFired = true;
            }

            // Act
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? udp, out Exception? tryCreateException);

            udp!.Bound += onBound;

            bool udpBound = udp.TryBind(localEndPoint, out Exception? tryBindException);

            udp.Bound -= onBound;

            bool udpClosed = udp.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpBound);
            Assert.True(boundEventFired);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.Null(tryCreateException);
            Assert.Null(tryBindException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void IsReceiving_AfterCreation_ShouldBeClosed()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = true;

            // Act
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out UDP? udp, out Exception? tryCreateException);
            bool udpClosed = udp!.TryClose(out Exception? tryCloseException);

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.Equal(Gate.Closed, udp.IsReceiving);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }

        [Fact]
        public void TryBind_WhenBindingFails_ShouldFireFailedToBind()
        {
            // Arrange
            IPv4EndPoint endPoint = new IPv4EndPoint();
            bool failedToBindEventFired = false;
            void onFailedToBind(UDP sender, ReadOnlyEndPoint localEndPoint, Exception exception)
            {
                failedToBindEventFired = true;
            }

            // Act
            bool firstUdpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? firstUdp, out Exception? tryCreateFirstUDPException);
            bool firstUdpBound = firstUdp!.TryBind(endPoint, out Exception? tryBindFirstException);
            bool localEndPointExtracted = firstUdp.TryGetLocalEndPoint(out ReadOnlyEndPoint? readOnlyLocalEndPoint);
            EndPoint localEndPoint = new EndPoint(readOnlyLocalEndPoint!);
            bool secondUdpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? secondUdp, out Exception? tryCreateSecondUDPException);

            secondUdp!.FailedToBind += onFailedToBind;

            bool secondUdpBound = secondUdp.TryBind(localEndPoint!, out Exception? tryBindSecondException);

            secondUdp.FailedToBind -= onFailedToBind;

            bool firstUdpClosed = firstUdp.TryClose(out Exception? tryCloseFirstException);
            bool secondUdpClosed = secondUdp.TryClose(out Exception? tryCloseSecondException);

            // Assert
            Assert.True(firstUdpCreated);
            Assert.True(secondUdpCreated);
            Assert.True(localEndPointExtracted);
            Assert.False(secondUdpBound);
            Assert.True(failedToBindEventFired);
            Assert.True(firstUdpClosed);
            Assert.True(secondUdpClosed);
            Assert.NotNull(firstUdp);
            Assert.NotNull(secondUdp);
            Assert.NotNull(readOnlyLocalEndPoint);
            Assert.Null(tryCreateFirstUDPException);
            Assert.Null(tryCreateSecondUDPException);
            Assert.Null(tryBindFirstException);
            Assert.NotNull(tryBindSecondException);
            Assert.Null(tryCloseFirstException);
            Assert.Null(tryCloseSecondException);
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
            void onFirstClosed(UDP sender)
            {
                firstClosed = true;
            }
            void onFirstFailedToClose(UDP sender, Exception exception)
            {
                firstFailedToClose = true;
            }
            void onSecondClosed(UDP sender)
            {
                secondClosed = true;
            }
            void onSecondFailedToClose(UDP sender, Exception exception)
            {
                secondFailedToClose = true;
            }

            // Act
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out UDP? udp, out Exception? tryCreateException);

            udp!.Closed += onFirstClosed;
            udp.FailedToClose += onFirstFailedToClose;

            bool firstUdpClosed = udp.TryClose(out Exception? tryCloseFirstException);

            udp.Closed -= onFirstClosed;
            udp.FailedToClose -= onFirstFailedToClose;

            udp.Closed += onSecondClosed;
            udp.FailedToClose += onSecondFailedToClose;

            bool secondUdpClosed = udp.TryClose(out Exception? tryCloseSecondException);

            udp.Closed -= onSecondClosed;
            udp.FailedToClose -= onSecondFailedToClose;

            // Assert
            Assert.True(udpCreated);
            Assert.True(firstUdpClosed);
            Assert.False(secondUdpClosed);
            Assert.True(firstClosed);
            Assert.False(firstFailedToClose);
            Assert.False(secondClosed);
            Assert.True(secondFailedToClose);
            Assert.NotNull(udp);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseFirstException);
            Assert.NotNull(tryCloseSecondException);
        }

        [Fact]
        public async Task BeginSendToAndBeginReceiveFrom_WhenRemoteUDPSentBytesToLocalUDP_ShouldReturnTrue()
        {
            // Arrange
            bool packetReceived = false;
            Exception? tryReceiveException = default;
            SemaphoreSlim semaphore = new SemaphoreSlim(0);
            void onPacketReceived(UDP sender, ReadOnlyEndPoint endPoint, IncomingPacket packet)
            {
                packetReceived = true;
                semaphore.Release();
            }
            void onFailedToReceive(UDP sender, Exception exception)
            {
                tryReceiveException = exception;
                semaphore.Release();
            }

            // Act
            IPv4EndPoint localEndPoint = new IPv4EndPoint();
            bool localUdpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? localUdp, out Exception? tryCreateLocalException);
            bool remoteUdpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? remoteUdp, out Exception? tryCreateRemoteException);
            IPv4EndPoint remoteBindEndPoint = new IPv4EndPoint();
            bool localUdpBound = localUdp!.TryBind(localEndPoint, out Exception? tryBindLocalException);
            bool remoteUdpBound = remoteUdp!.TryBind(remoteBindEndPoint, out Exception? tryBindRemoteException);
            bool localEndPointExtracted = localUdp.TryGetLocalEndPoint(out ReadOnlyEndPoint? localEndPointReadOnly);
            ushort localPort = ((ReadOnlyIPv4EndPoint)localEndPointReadOnly!).Port;
            bool destinationEndPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", localPort, out IPv4EndPoint? destinationEndPoint, out Exception? tryCreateDestinationEndPointException);

            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];

            localUdp.PacketReceived += onPacketReceived;
            localUdp.FailedToReceive += onFailedToReceive;

            _ = localUdp.BeginReceiveFrom();
            await remoteUdp.BeginSendTo(dataToSend, dataToSend.Length, destinationEndPoint!);

            await semaphore.WaitAsync(TimeSpan.FromSeconds(3));

            localUdp.PacketReceived -= onPacketReceived;
            localUdp.FailedToReceive -= onFailedToReceive;

            bool localUdpClosed = localUdp.TryClose(out Exception? tryCloseLocalException);
            bool remoteUdpClosed = remoteUdp.TryClose(out Exception? tryCloseRemoteException);

            // Assert
            Assert.True(packetReceived, $"packetReceived={packetReceived} tryReceiveException={tryReceiveException?.Message ?? "null"}");
            Assert.True(localUdpCreated);
            Assert.True(remoteUdpCreated);
            Assert.True(localUdpBound);
            Assert.True(remoteUdpBound);
            Assert.True(localEndPointExtracted);
            Assert.True(destinationEndPointCreated);
            Assert.True(localUdpClosed);
            Assert.True(remoteUdpClosed);
            Assert.NotNull(localUdp);
            Assert.NotNull(remoteUdp);
            Assert.NotNull(destinationEndPoint);
            Assert.Null(tryCreateLocalException);
            Assert.Null(tryCreateRemoteException);
            Assert.Null(tryBindLocalException);
            Assert.Null(tryBindRemoteException);
            Assert.Null(tryCreateDestinationEndPointException);
            Assert.Null(tryReceiveException);
            Assert.Null(tryCloseLocalException);
            Assert.Null(tryCloseRemoteException);
        }

        [Fact]
        public async Task BeginSendTo_WhenUSocketIsNotConnectedAndTriesToSend_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            byte[] dataToSend = [sizeof(ushort), sizeof(uint), sizeof(ulong)];
            IPv4EndPoint destinationEndPoint = new IPv4EndPoint(0);
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? udp, out Exception? tryCreateException);
            bool udpClosed = udp!.TryClose(out Exception? tryCloseException);

            // Act — send after close should fail
            Exception? trySendException = default;
            void onFailedToSend(UDP sender, Exception exception)
            {
                trySendException = exception;
            }

            udp.FailedToSend += onFailedToSend;
            await udp.BeginSendTo(dataToSend, dataToSend.Length, destinationEndPoint);
            udp.FailedToSend -= onFailedToSend;

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.Null(tryCreateException);
            Assert.NotNull(trySendException);
        }

        [Fact]
        public async Task BeginReceiveFrom_WhenSocketIsNotConnectedAndTriesToReceive_ShouldReturnFalseAndAssignAnException()
        {
            // Arrange
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, 1024, true, out UDP? udp, out Exception? tryCreateException);
            bool udpClosed = udp!.TryClose(out Exception? tryCloseException);

            // Act — receive after close should fail
            Exception? tryReceiveException = default;
            void onFailedToReceive(UDP sender, Exception exception)
            {
                tryReceiveException = exception;
            }

            udp.FailedToReceive += onFailedToReceive;
            await udp.BeginReceiveFrom();
            udp.FailedToReceive -= onFailedToReceive;

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpClosed);
            Assert.NotNull(udp);
            Assert.Null(tryCreateException);
            Assert.NotNull(tryReceiveException);
        }

        [Fact]
        public void TryClose_WhenClosedSubscriptionAdded_ShouldFireClosed()
        {
            // Arrange
            int bufferSize = 1024;
            bool inBigEndian = true;
            bool closed = false;
            bool failedToClose = false;
            void onClosed(UDP sender)
            {
                closed = true;
            }
            void onFailedToClose(UDP sender, Exception exception)
            {
                failedToClose = true;
            }

            // Act
            bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out UDP? udp, out Exception? tryCreateException);

            udp!.Closed += onClosed;
            udp.FailedToClose += onFailedToClose;

            bool udpClosed = udp.TryClose(out Exception? tryCloseException);

            udp.Closed -= onClosed;
            udp.FailedToClose -= onFailedToClose;

            // Assert
            Assert.True(udpCreated);
            Assert.True(udpClosed);
            Assert.True(closed);
            Assert.False(failedToClose);
            Assert.NotNull(udp);
            Assert.Null(tryCreateException);
            Assert.Null(tryCloseException);
        }
    }
}
