using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using System;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class IPv6EndPointTests
    {
        [Fact]
        public void TryCreate_WhenUsedWithCorrectAddressAndPort_ShouldReturnTrue()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = IPv6EndPoint.TryCreate("::1", port, out IPv6EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.True(endPointCreated);
            Assert.Equal(endPoint!.AddressFamily, (ushort)AddressFamily.IPv6);
            Assert.Equal(endPoint.Address, IPv6EndPoint.Loopback);
            Assert.Equal(endPoint.Port, port);
            Assert.Null(exception);
        }

        [Fact]
        public void TryCreate_WhenUsedWithWrongAddress_ShouldReturnFalseAndAssignException()
        {
            // Arrange
            ushort port = 3666;

            // Act
            bool endPointCreated = IPv6EndPoint.TryCreate("260.0.0.1", port, out IPv6EndPoint? endPoint, out Exception? exception);

            // Assert
            Assert.False(endPointCreated);
            Assert.Null(endPoint);
            Assert.NotNull(exception);
        }

        [Fact]
        public void Constructor_WhenUsedWithDefault_ShouldCreateAnyEndPoint()
        {
            // Act
            IPv6EndPoint endPoint = new IPv6EndPoint();

            // Assert
            Assert.Equal((ushort)AddressFamily.IPv6, (ushort)endPoint.AddressFamily);
            Assert.Equal(new byte[16], endPoint.Address);
            Assert.Equal(0, endPoint.Port);
        }

        [Fact]
        public void Constructor_WhenUsedWithPort_ShouldSetPort()
        {
            // Arrange
            ushort port = 8080;

            // Act
            IPv6EndPoint endPoint = new IPv6EndPoint(port);

            // Assert
            Assert.Equal(port, endPoint.Port);
        }

        [Fact]
        public void Constructor_WhenUsedWithPortAndLoopback_ShouldSetBoth()
        {
            // Arrange
            ushort port = 443;

            // Act
            IPv6EndPoint endPoint = new IPv6EndPoint(port, IPv6EndPoint.Loopback);

            // Assert
            Assert.Equal(port, endPoint.Port);
            Assert.Equal(IPv6EndPoint.Loopback, endPoint.Address);
        }

        [Fact]
        public void Constructor_WhenUsedWithAddressSpan_ShouldSetAddress()
        {
            // Arrange
            byte[] address = new byte[16];
            address[15] = 1;

            // Act
            IPv6EndPoint endPoint = new IPv6EndPoint(address.AsSpan());

            // Assert
            Assert.Equal(address, endPoint.Address);
        }

        [Fact]
        public void Port_WhenSet_ShouldUpdatePort()
        {
            // Arrange
            IPv6EndPoint endPoint = new IPv6EndPoint();

            // Act
            endPoint.Port = 1234;

            // Assert
            Assert.Equal(1234, endPoint.Port);
        }

        [Fact]
        public void FlowInformation_WhenSet_ShouldUpdateFlowInformation()
        {
            // Arrange
            IPv6EndPoint endPoint = new IPv6EndPoint();
            uint flowInfo = 0x12345678;

            // Act
            endPoint.FlowInformation = flowInfo;

            // Assert
            Assert.Equal(flowInfo, endPoint.FlowInformation);
        }

        [Fact]
        public void ScopeId_WhenSet_ShouldUpdateScopeId()
        {
            // Arrange
            IPv6EndPoint endPoint = new IPv6EndPoint(443, IPv6EndPoint.Loopback);
            uint scopeId = 5;

            // Act
            endPoint.ScopeId = scopeId;

            // Assert
            Assert.Equal(scopeId, endPoint.ScopeId);
        }

        [Fact]
        public void ToReadOnly_ShouldReturnReadOnlyCopy()
        {
            // Arrange
            IPv6EndPoint endPoint = new IPv6EndPoint(3666, IPv6EndPoint.Loopback);

            // Act
            ReadOnlyIPv6EndPoint readOnly = endPoint.ToReadOnly();
            endPoint.Port = 0;

            // Assert
            Assert.Equal(3666, readOnly.Port);
            Assert.Equal(IPv6EndPoint.Loopback, readOnly.Address);
        }

        [Fact]
        public void Any_WhenRead_ShouldReturnWildcardAddress()
        {
            // Assert
            Assert.Equal(new byte[16], IPv6EndPoint.Any);
        }

        [Fact]
        public void Loopback_WhenRead_ShouldReturnLoopbackAddress()
        {
            // Assert
            Assert.Equal(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 }, IPv6EndPoint.Loopback);
        }
    }
}
