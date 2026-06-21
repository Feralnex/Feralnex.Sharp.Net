using Feralnex.Sharp.Net.Communication;
using System;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class IncomingPacketTests
    {
        [Fact]
        public void Constructor_WhenUsedWithPacket_ShouldHaveSameLength()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            packet.Write(42, true);
            packet.Length = packet.WritePosition;

            // Act
            IncomingPacket incoming = new IncomingPacket(packet);

            // Assert
            Assert.Equal(packet.Length, incoming.Length);
        }

        [Fact]
        public void ImplicitConversion_WhenConvertingPacket_ShouldCreateIncomingPacket()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            packet.Write(42, true);
            packet.ReadPosition = 0;

            // Act
            IncomingPacket incoming = packet;
            int result = incoming.Read<int>(true);

            // Assert
            Assert.Equal(42, result);
        }

        [Fact]
        public void Read_WhenReadingInteger_ShouldReturnWrittenValue()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            packet.Write(42, true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;

            // Act
            int result = incoming.Read<int>(true);

            // Assert
            Assert.Equal(42, result);
        }

        [Fact]
        public void Read_WhenReadingByte_ShouldReturnWrittenValue()
        {
            // Arrange
            Packet packet = new Packet(1);
            packet.Write((byte)7, true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;

            // Act
            byte result = incoming.Read(true);

            // Assert
            Assert.Equal(7, result);
        }

        [Fact]
        public void TryRead_WhenReadingByte_ShouldReturnTrueIfDataAvailable()
        {
            // Arrange
            Packet packet = new Packet(1);
            packet.Write((byte)5, true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;

            // Act
            bool result = incoming.TryRead(out byte value, true);

            // Assert
            Assert.True(result);
            Assert.Equal(5, value);
        }

        [Fact]
        public void TryRead_WhenBufferIsEmpty_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            packet.Write(42, true);
            IncomingPacket incoming = packet;

            // Act
            int first = incoming.Read<int>(true);
            bool result = incoming.TryRead(true, out int value);

            // Assert
            Assert.Equal(42, first);
            Assert.False(result);
            Assert.Equal(default, value);
        }

        [Fact]
        public void TryRead_WhenReadingStringWithDeclaredLengthLongerThanAvailable_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(10);
            packet.Write(100, true);
            byte[] data = [0x48, 0x65];
            packet.Write(data.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;

            // Act
            bool result = incoming.TryRead(true, out string? value, true);

            // Assert
            Assert.False(result);
            Assert.Null(value);
        }

        [Fact]
        public void TryRead_WhenReadingStringWithInsufficientDataForLengthPrefix_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(1);
            packet.Write((byte)42, true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;

            // Act
            bool result = incoming.TryRead(true, out string? value, true);

            // Assert
            Assert.False(result);
            Assert.Null(value);
        }

        [Fact]
        public void TryRead_WhenReadingByteFromEmptyBuffer_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(1);
            IncomingPacket incoming = packet;

            // Act
            bool result = incoming.TryRead(out byte value, true);

            // Assert
            Assert.False(result);
            Assert.Equal(default, value);
        }

        [Fact]
        public void ReadPosition_WhenSetAfterConstruction_ShouldAffectReads()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) * 2);
            packet.Write(10, true);
            packet.Write(20, true);
            packet.ReadPosition = sizeof(int);
            IncomingPacket incoming = packet;

            // Act
            int result = incoming.Read<int>(true);

            // Assert
            Assert.Equal(20, result);
        }

        [Fact]
        public void ReadPosition_WhenSetViaIncomingPacket_ShouldAffectSubsequentReads()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) * 2);
            packet.Write(10, true);
            packet.Write(20, true);
            IncomingPacket incoming = packet;

            // Act
            incoming.ReadPosition = sizeof(int);
            int result = incoming.Read<int>(true);

            // Assert
            Assert.Equal(20, result);
        }

        [Fact]
        public void Read_WhenReadingBytesToSpan_ShouldReturnWrittenData()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [10, 20, 30, 40];
            packet.Write(values.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;
            byte[] destination = new byte[4];

            // Act
            incoming.Read(destination.AsSpan(), moveRead: true);

            // Assert
            Assert.Equal(values, destination);
        }

        [Fact]
        public void TryRead_WhenReadingBytesToSpanWithEnoughData_ShouldReturnTrue()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [10, 20, 30, 40];
            packet.Write(values.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;
            byte[] destination = new byte[2];

            // Act
            bool result = incoming.TryRead(destination.AsSpan(), moveRead: true);

            // Assert
            Assert.True(result);
            Assert.Equal(10, destination[0]);
            Assert.Equal(20, destination[1]);
        }

        [Fact]
        public void TryRead_WhenReadingBytesToSpanWithInsufficientData_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(2);
            byte[] values = [10, 20];
            packet.Write(values.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;
            byte[] destination = new byte[4];

            // Act
            bool result = incoming.TryRead(destination.AsSpan(), moveRead: true);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ReadString_WhenReadingWrittenString_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(256);
            packet.Write("Hello", true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;

            // Act
            string result = incoming.ReadString(true);

            // Assert
            Assert.Equal("Hello", result);
        }

        [Fact]
        public void ReadAndTryRead_WhenReadingMultipleTypes_ShouldReturnInOrder()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) + sizeof(short));
            packet.Write(100, true);
            packet.Write((short)200, true);
            packet.ReadPosition = 0;
            IncomingPacket incoming = packet;

            // Act
            int intResult = incoming.Read<int>(true);
            short shortResult = incoming.Read<short>(true);

            // Assert
            Assert.Equal(100, intResult);
            Assert.Equal(200, shortResult);
        }
    }
}
