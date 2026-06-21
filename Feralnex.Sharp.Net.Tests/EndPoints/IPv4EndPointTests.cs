using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using System;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class IPv4EndPointTests
    {
        [Fact]
        public void TryCreate_WhenUsedWithCorrectAddressAndPort_ShouldReturnTrue()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = IPv4EndPoint.TryCreate("127.0.0.1", port, out IPv4EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.True(endPointCreated);
            Assert.Equal(endPoint!.AddressFamily, (ushort)AddressFamily.IPv4);
            Assert.Equal(endPoint.Address, IPv4EndPoint.Loopback);
            Assert.Equal(endPoint.Port, port);
            Assert.Null(exception);
        }

        [Fact]
        public void TryCreate_WhenUsedWithWrongAddress_ShouldReturnFalseAndAssignException()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = IPv4EndPoint.TryCreate("260.0.0.1", port, out IPv4EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.False(endPointCreated);
            Assert.Null(endPoint);
            Assert.NotNull(exception);
        }

        [Fact]
        public void Constructor_WhenUsedWithDefault_ShouldCreateAnyEndPoint()
        {
            // Act
            IPv4EndPoint endPoint = new IPv4EndPoint();

            // Assert
            Assert.Equal((ushort)AddressFamily.IPv4, (ushort)endPoint.AddressFamily);
            Assert.Equal(new byte[] { 0, 0, 0, 0 }, endPoint.Address);
            Assert.Equal(0, endPoint.Port);
        }

        [Fact]
        public void Constructor_WhenUsedWithPort_ShouldSetPort()
        {
            // Arrange
            ushort port = 8080;

            // Act
            IPv4EndPoint endPoint = new IPv4EndPoint(port);

            // Assert
            Assert.Equal(port, endPoint.Port);
        }

        [Fact]
        public void Constructor_WhenUsedWithPortAndAddress_ShouldSetBoth()
        {
            // Arrange
            ushort port = 443;

            // Act
            IPv4EndPoint endPoint = new IPv4EndPoint(port, ReadOnlyIPv4EndPoint.Loopback);

            // Assert
            Assert.Equal(port, endPoint.Port);
            Assert.Equal(ReadOnlyIPv4EndPoint.Loopback, endPoint.Address);
        }

        [Fact]
        public void Constructor_WhenUsedWithAddressSpan_ShouldSetAddress()
        {
            // Arrange
            byte[] address = [10, 0, 0, 1];

            // Act
            IPv4EndPoint endPoint = new IPv4EndPoint(address.AsSpan());

            // Assert
            Assert.Equal(address, endPoint.Address);
        }

        [Fact]
        public void Port_WhenSet_ShouldUpdatePort()
        {
            // Arrange
            IPv4EndPoint endPoint = new IPv4EndPoint();

            // Act
            endPoint.Port = 1234;

            // Assert
            Assert.Equal(1234, endPoint.Port);
        }

        [Fact]
        public void Address_WhenSet_ShouldUpdateAddress()
        {
            // Arrange
            IPv4EndPoint endPoint = new IPv4EndPoint();
            byte[] newAddress = [192, 168, 1, 1];

            // Act
            endPoint.Address = newAddress.AsSpan();

            // Assert
            Assert.Equal(newAddress, endPoint.Address);
        }

        [Fact]
        public void ToReadOnly_ShouldReturnReadOnlyCopy()
        {
            // Arrange
            IPv4EndPoint endPoint = new IPv4EndPoint(3666, ReadOnlyIPv4EndPoint.Loopback);

            // Act
            ReadOnlyIPv4EndPoint readOnly = endPoint.ToReadOnly();
            endPoint.Port = 0;

            // Assert
            Assert.Equal(3666, readOnly.Port);
            Assert.Equal(ReadOnlyIPv4EndPoint.Loopback, readOnly.Address);
        }

        [Fact]
        public void Any_WhenRead_ShouldReturnWildcardAddress()
        {
            // Assert
            Assert.Equal(new byte[] { 0, 0, 0, 0 }, IPv4EndPoint.Any);
        }

        [Fact]
        public void Loopback_WhenRead_ShouldReturnLoopbackAddress()
        {
            // Assert
            Assert.Equal(new byte[] { 127, 0, 0, 1 }, IPv4EndPoint.Loopback);
        }
    }
}
