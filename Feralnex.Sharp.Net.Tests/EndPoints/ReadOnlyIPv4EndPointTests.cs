using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using System;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class ReadOnlyIPv4EndPointTests
    {
        [Fact]
        public void TryCreate_WhenUsedWithCorrectAddressAndPort_ShouldReturnTrue()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = ReadOnlyIPv4EndPoint.TryCreate("127.0.0.1", port, out ReadOnlyIPv4EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.True(endPointCreated);
            Assert.Equal(endPoint!.AddressFamily, (ushort)AddressFamily.IPv4);
            Assert.Equal(endPoint.Address, ReadOnlyIPv4EndPoint.Loopback);
            Assert.Equal(endPoint.Port, port);
            Assert.Null(exception);
        }

        [Fact]
        public void TryCreate_WhenUsedWithWrongAddress_ShouldReturnFalseAndAssignException()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = ReadOnlyIPv4EndPoint.TryCreate("260.0.0.1", port, out ReadOnlyIPv4EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.False(endPointCreated);
            Assert.Null(endPoint);
            Assert.NotNull(exception);
        }

        [Fact]
        public void Constructor_WhenUsedWithMutableEndPoint_ShouldCopyAddressAndPort()
        {
            // Arrange
            IPv4EndPoint mutable = new IPv4EndPoint(3666, ReadOnlyIPv4EndPoint.Loopback);

            // Act
            ReadOnlyIPv4EndPoint readOnly = new ReadOnlyIPv4EndPoint(mutable);
            mutable.Port = 0;

            // Assert
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)readOnly.AddressFamily);
            Assert.Equal(3666, readOnly.Port);
            Assert.Equal(ReadOnlyIPv4EndPoint.Loopback.ToArray(), readOnly.Address.ToArray());
        }

        [Fact]
        public void Constructor_WhenUsedWithPort_ShouldSetPort()
        {
            // Arrange
            ushort port = 8080;

            // Act
            ReadOnlyIPv4EndPoint endPoint = new ReadOnlyIPv4EndPoint(port);

            // Assert
            Assert.Equal(port, endPoint.Port);
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)endPoint.AddressFamily);
        }

        [Fact]
        public void Constructor_WhenUsedWithPortAndAddress_ShouldSetPortAndAddress()
        {
            // Arrange
            ushort port = 443;

            // Act
            ReadOnlyIPv4EndPoint endPoint = new ReadOnlyIPv4EndPoint(port, ReadOnlyIPv4EndPoint.Loopback);

            // Assert
            Assert.Equal(port, endPoint.Port);
            Assert.Equal(ReadOnlyIPv4EndPoint.Loopback.ToArray(), endPoint.Address.ToArray());
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)endPoint.AddressFamily);
        }

        [Fact]
        public void Constructor_WhenUsedWithAddress_ShouldSetAddress()
        {
            // Act
            ReadOnlyIPv4EndPoint endPoint = new ReadOnlyIPv4EndPoint(ReadOnlyIPv4EndPoint.Loopback);

            // Assert
            Assert.Equal(ReadOnlyIPv4EndPoint.Loopback.ToArray(), endPoint.Address.ToArray());
        }

        [Fact]
        public void Any_WhenRead_ShouldReturnWildcardAddress()
        {
            // Assert
            Assert.Equal(new byte[] { 0, 0, 0, 0 }, ReadOnlyIPv4EndPoint.Any);
        }

        [Fact]
        public void Loopback_WhenRead_ShouldReturnLoopbackAddress()
        {
            // Assert
            Assert.Equal(new byte[] { 127, 0, 0, 1 }, ReadOnlyIPv4EndPoint.Loopback);
        }
    }
}
