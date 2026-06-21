using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class IPv6ConfigurationTests
    {
        [Fact]
        public void IPv6_WhenUsedWithSocketType_ShouldReturnCachedConfiguration()
        {
            // Act
            Configuration first = Configuration.IPv6(SocketType.Stream);
            Configuration second = Configuration.IPv6(SocketType.Stream);

            // Assert
            Assert.Same(first, second);
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)first.AddressFamily);
            Assert.Equal(SocketType.Stream, first.SocketType);
            Assert.Equal(ProtocolType.IP, first.Protocol);
        }

        [Fact]
        public void IPv4AndIPv6_WhenRequestedWithSameSocketType_ShouldReturnDifferentConfigurations()
        {
            // Act
            Configuration ipv4 = Configuration.IPv4(SocketType.Stream);
            Configuration ipv6 = Configuration.IPv6(SocketType.Stream);

            // Assert
            Assert.NotSame(ipv4, ipv6);
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)ipv4.AddressFamily);
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)ipv6.AddressFamily);
        }

        [Fact]
        public void AcquireEndPoint_WhenUsedWithIPv6Configuration_ShouldReturnIPv6EndPoint()
        {
            // Arrange
            Configuration configuration = Configuration.IPv6(SocketType.Datagram);

            // Act
            IPv6EndPoint endPoint = (IPv6EndPoint)configuration.AcquireEndPoint();

            // Assert
            Assert.NotNull(endPoint);
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)endPoint.AddressFamily);
        }

        [Fact]
        public void IPv6_WhenUsedWithSocketTypeAndProtocol_ShouldReturnCachedConfiguration()
        {
            // Act
            Configuration first = Configuration.IPv6(SocketType.Stream, ProtocolType.TCP);
            Configuration second = Configuration.IPv6(SocketType.Stream, ProtocolType.TCP);

            // Assert
            Assert.Same(first, second);
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)first.AddressFamily);
            Assert.Equal(SocketType.Stream, first.SocketType);
            Assert.Equal(ProtocolType.TCP, first.Protocol);
        }


    }
}
