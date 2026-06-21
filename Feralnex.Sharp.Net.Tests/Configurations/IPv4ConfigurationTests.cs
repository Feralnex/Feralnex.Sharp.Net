using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class IPv4ConfigurationTests
    {
        [Fact]
        public void IPv4_WhenUsedWithSocketType_ShouldReturnCachedConfiguration()
        {
            // Act
            Configuration first = Configuration.IPv4(SocketType.Stream);
            Configuration second = Configuration.IPv4(SocketType.Stream);

            // Assert
            Assert.Same(first, second);
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)first.AddressFamily);
            Assert.Equal(SocketType.Stream, first.SocketType);
            Assert.Equal(ProtocolType.IP, first.Protocol);
        }

        [Fact]
        public void IPv4_WhenUsedWithSocketTypeAndProtocol_ShouldReturnCachedConfiguration()
        {
            // Act
            Configuration first = Configuration.IPv4(SocketType.Stream, ProtocolType.TCP);
            Configuration second = Configuration.IPv4(SocketType.Stream, ProtocolType.TCP);

            // Assert
            Assert.Same(first, second);
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)first.AddressFamily);
            Assert.Equal(SocketType.Stream, first.SocketType);
            Assert.Equal(ProtocolType.TCP, first.Protocol);
        }

        [Fact]
        public void IPv4_WhenUsedWithDifferentSocketType_ShouldReturnDifferentConfiguration()
        {
            // Act
            Configuration stream = Configuration.IPv4(SocketType.Stream);
            Configuration datagram = Configuration.IPv4(SocketType.Datagram);

            // Assert
            Assert.NotSame(stream, datagram);
            Assert.Equal(SocketType.Stream, stream.SocketType);
            Assert.Equal(SocketType.Datagram, datagram.SocketType);
        }

        [Fact]
        public void AcquireEndPoint_WhenUsedWithIPv4Configuration_ShouldReturnIPv4EndPoint()
        {
            // Arrange
            Configuration configuration = Configuration.IPv4(SocketType.Stream);

            // Act
            IPv4EndPoint endPoint = (IPv4EndPoint)configuration.AcquireEndPoint();

            // Assert
            Assert.NotNull(endPoint);
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)endPoint.AddressFamily);
        }
    }
}
