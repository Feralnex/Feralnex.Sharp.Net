using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using System;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class ReadOnlyIPv6EndPointTests
    {
        [Fact]
        public void TryCreate_WhenUsedWithCorrectAddressAndPort_ShouldReturnTrue()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = ReadOnlyIPv6EndPoint.TryCreate("::1", port, out ReadOnlyIPv6EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.True(endPointCreated);
            Assert.Equal(endPoint!.AddressFamily, (ushort)AddressFamily.IPv6);
            Assert.Equal(endPoint.Address, ReadOnlyIPv6EndPoint.Loopback);
            Assert.Equal(endPoint.Port, port);
            Assert.Null(exception);
        }

        [Fact]
        public void TryCreate_WhenUsedWithWrongAddress_ShouldReturnFalseAndAssignException()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = ReadOnlyIPv6EndPoint.TryCreate("260.0.0.1", port, out ReadOnlyIPv6EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.False(endPointCreated);
            Assert.Null(endPoint);
            Assert.NotNull(exception);
        }

        [Fact]
        public void Constructor_WhenUsedWithMutableEndPoint_ShouldCopyAddressAndPort()
        {
            // Arrange
            IPv6EndPoint mutable = new IPv6EndPoint(3666, ReadOnlyIPv6EndPoint.Loopback);

            // Act
            ReadOnlyIPv6EndPoint readOnly = new ReadOnlyIPv6EndPoint(mutable);

            // Assert
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)readOnly.AddressFamily);
            Assert.Equal(3666, readOnly.Port);
            Assert.Equal(ReadOnlyIPv6EndPoint.Loopback, readOnly.Address);
        }

        [Fact]
        public void Constructor_WhenUsedWithPort_ShouldSetPort()
        {
            // Arrange
            ushort port = 8080;

            // Act
            ReadOnlyIPv6EndPoint endPoint = new ReadOnlyIPv6EndPoint(port);

            // Assert
            Assert.Equal(port, endPoint.Port);
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)endPoint.AddressFamily);
        }

        [Fact]
        public void Constructor_WhenUsedWithPortAndAddress_ShouldSetPortAndAddress()
        {
            // Arrange
            ushort port = 443;

            // Act
            ReadOnlyIPv6EndPoint endPoint = new ReadOnlyIPv6EndPoint(port, ReadOnlyIPv6EndPoint.Loopback);

            // Assert
            Assert.Equal(port, endPoint.Port);
            Assert.Equal(ReadOnlyIPv6EndPoint.Loopback.ToArray(), endPoint.Address.ToArray());
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)endPoint.AddressFamily);
        }

        [Fact]
        public void Constructor_WhenUsedWithAddress_ShouldSetAddress()
        {
            // Act
            ReadOnlyIPv6EndPoint endPoint = new ReadOnlyIPv6EndPoint(ReadOnlyIPv6EndPoint.Loopback);

            // Assert
            Assert.Equal(ReadOnlyIPv6EndPoint.Loopback.ToArray(), endPoint.Address.ToArray());
        }

        [Fact]
        public void Any_WhenRead_ShouldReturnWildcardAddress()
        {
            // Assert
            Assert.Equal(new byte[16], ReadOnlyIPv6EndPoint.Any);
        }

        [Fact]
        public void Loopback_WhenRead_ShouldReturnLoopbackAddress()
        {
            // Assert
            Assert.Equal(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 }, ReadOnlyIPv6EndPoint.Loopback);
        }
    }
}
