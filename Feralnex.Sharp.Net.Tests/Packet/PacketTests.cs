using Feralnex.Sharp.Net.Communication;
using System;
using Xunit;

namespace Feralnex.Sharp.Net.Tests
{
    [Collection(nameof(Net))]
    public class PacketTests
    {
        [Fact]
        public void Constructor_WhenUsedWithSize_ShouldCreateBufferOfThatSize()
        {
            // Arrange
            int size = 1024;

            // Act
            Packet packet = new Packet(size);

            // Assert
            Assert.Equal(size, packet.Buffer.Length);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingInteger_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            int value = 42;

            // Act
            packet.Write(value, true);
            packet.ReadPosition = 0;
            int result = packet.Read<int>(true);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingInLittleEndian_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            int value = 42;

            // Act
            packet.Write(value, false);
            packet.ReadPosition = 0;
            int result = packet.Read<int>(false);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingByte_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(sizeof(byte));
            byte value = 7;

            // Act
            packet.Write(value, true);
            packet.ReadPosition = 0;
            byte result = packet.Read<byte>(true);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingLong_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(sizeof(long));
            long value = 1234567890123L;

            // Act
            packet.Write(value, true);
            packet.ReadPosition = 0;
            long result = packet.Read<long>(true);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingFloat_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(sizeof(float));
            float value = 3.14f;

            // Act
            packet.Write(value, true);
            packet.ReadPosition = 0;
            float result = packet.Read<float>(true);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingMultipleValuesInOrder_ShouldReturnOriginalValues()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) + sizeof(short) + sizeof(byte));
            int intValue = 1000;
            short shortValue = 255;
            byte byteValue = 1;

            // Act
            packet.Write(intValue, true);
            packet.Write(shortValue, true);
            packet.Write(byteValue, true);
            packet.ReadPosition = 0;
            int intResult = packet.Read<int>(true);
            short shortResult = packet.Read<short>(true);
            byte byteResult = packet.Read<byte>(true);

            // Assert
            Assert.Equal(intValue, intResult);
            Assert.Equal(shortValue, shortResult);
            Assert.Equal(byteValue, byteResult);
        }

        [Fact]
        public void WriteAndRead_WhenWritingExactlyToBufferSize_ShouldSucceed()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            int value = 42;

            // Act
            int written = packet.Write(value, true);

            // Assert
            Assert.Equal(sizeof(int), written);
            Assert.Equal(sizeof(int), packet.WritePosition);
        }

        [Fact]
        public void Write_WhenWritingSpanBeyondBufferSize_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            Packet packet = new Packet(2);
            byte[] values = [1, 2, 3, 4];

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => packet.Write(values.AsSpan(), moveWrite: true));
        }

        [Fact]
        public void Write_WhenWritingSpanWithExplicitLengthBeyondBufferSize_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            Packet packet = new Packet(2);
            byte[] values = [1, 2, 3, 4];

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => packet.Write(values.AsSpan(), 4, moveWrite: true));
        }

        [Fact]
        public void Write_WhenWritingSpanWithStartIndexAndLengthBeyondBufferSize_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            Packet packet = new Packet(2);
            byte[] values = [1, 2, 3, 4];

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => packet.Write(values.AsSpan(), 0, 4, moveWrite: true));
        }

        [Fact]
        public void Write_WhenWritingBeyondBufferSize_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            Packet packet = new Packet(4);

            // Act
            packet.Write(100, true);

            // Assert
            Assert.Throws<IndexOutOfRangeException>(() => packet.Write(200, true));
        }

        [Fact]
        public void TryRead_WhenBufferIsEmpty_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));

            // Act
            bool result = packet.TryRead(true, out int value);

            // Assert
            Assert.False(result);
            Assert.Equal(default, value);
        }

        [Fact]
        public void WriteAndRead_WhenNotMovingWritePosition_WritePositionShouldStay()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) * 2);
            int firstValue = 10;
            int secondValue = 20;

            // Act
            packet.Write(firstValue, true, moveWrite: true);
            packet.Write(secondValue, true, moveWrite: false);
            packet.ReadPosition = 0;
            int firstResult = packet.Read<int>(true);

            // Assert
            Assert.Equal(firstValue, firstResult);
            Assert.Equal(sizeof(int), packet.WritePosition);
        }

        [Fact]
        public void TryRead_WhenNotMovingReadPosition_ReadPositionShouldStay()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            packet.Write(42, true);
            packet.ReadPosition = 0;

            // Act
            bool firstResult = packet.TryRead(true, out int firstValue, moveRead: true);
            int savedPosition = packet.ReadPosition;
            bool secondResult = packet.TryRead(true, out int secondValue, moveRead: false);

            // Assert
            Assert.True(firstResult);
            Assert.Equal(42, firstValue);
            Assert.False(secondResult);
            Assert.Equal(savedPosition, packet.ReadPosition);
        }

        [Fact]
        public void TryRead_WhenReadingByte_ShouldReturnTrueIfDataAvailable()
        {
            // Arrange
            Packet packet = new Packet(1);
            packet.Write((byte)5, true);
            packet.ReadPosition = 0;

            // Act
            bool result = packet.TryRead(out byte value, moveRead: true);

            // Assert
            Assert.True(result);
            Assert.Equal(5, value);
        }

        [Fact]
        public void TryRead_WhenReadingByteFromEmptyBuffer_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(1);

            // Act
            bool result = packet.TryRead(out byte value, moveRead: true);

            // Assert
            Assert.False(result);
            Assert.Equal(default, value);
        }

        [Fact]
        public void Read_WhenReadingByte_ShouldReturnValue()
        {
            // Arrange
            Packet packet = new Packet(1);
            packet.Write((byte)7, true);
            packet.ReadPosition = 0;

            // Act
            byte result = packet.Read(moveRead: true);

            // Assert
            Assert.Equal(7, result);
        }

        [Fact]
        public void Read_WhenReadingBeyondBuffer_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            Packet packet = new Packet(1);

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => packet.Read(moveRead: true));
        }

        [Fact]
        public void Read_WhenReadingGenericBeyondBuffer_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            Packet packet = new Packet(1);

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => packet.Read<int>(true));
        }

        [Fact]
        public void Length_AfterWrite_ShouldReflectWrittenData()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            int value = 42;

            // Act
            packet.Write(value, true);
            packet.Length = packet.WritePosition;

            // Assert
            Assert.Equal(sizeof(int), packet.Length);
        }

        [Fact]
        public void ReadPosition_WhenSetToZeroAfterWrite_ShouldReadFromBeginning()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) * 2);
            packet.Write(42, true);
            packet.Write(100, true);
            packet.ReadPosition = 0;

            // Act
            int first = packet.Read<int>(true);
            int second = packet.Read<int>(true);

            // Assert
            Assert.Equal(42, first);
            Assert.Equal(100, second);
        }

        [Fact]
        public void Write_WhenWritingByteSpan_ShouldWriteAllBytes()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [1, 2, 3, 4];

            // Act
            int written = packet.Write(values.AsSpan(), moveWrite: true);

            // Assert
            Assert.Equal(4, written);
            Assert.Equal(4, packet.WritePosition);
        }

        [Fact]
        public void Write_WhenWritingByteSpanWithExplicitLength_ShouldWriteSpecifiedBytes()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [1, 2, 3, 4];

            // Act
            int written = packet.Write(values.AsSpan(), 2, moveWrite: true);

            // Assert
            Assert.Equal(2, written);
            Assert.Equal(2, packet.WritePosition);
        }

        [Fact]
        public void Write_WhenWritingByteSpanWithStartIndexAndLength_ShouldWriteSpecifiedRange()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [1, 2, 3, 4];

            // Act
            int written = packet.Write(values.AsSpan(), 1, 2, moveWrite: true);

            // Assert
            Assert.Equal(2, written);
            Assert.Equal(2, packet.WritePosition);
        }

        [Fact]
        public void Read_WhenReadingBytesToSpan_ShouldReturnWrittenData()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [10, 20, 30, 40];
            packet.Write(values.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;
            byte[] destination = new byte[4];

            // Act
            packet.Read(destination.AsSpan(), moveRead: true);

            // Assert
            Assert.Equal(values, destination);
        }

        [Fact]
        public void Read_WhenReadingBytesToSpanWithInsufficientData_ShouldThrowIndexOutOfRangeException()
        {
            // Arrange
            Packet packet = new Packet(2);
            byte[] values = [10, 20];
            packet.Write(values.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;
            byte[] destination = new byte[4];

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => packet.Read(destination.AsSpan(), moveRead: true));
        }

        [Fact]
        public void TryRead_WhenReadingBytesToSpanWithEnoughData_ShouldReturnTrue()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [10, 20, 30, 40];
            packet.Write(values.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;
            byte[] destination = new byte[2];

            // Act
            bool result = packet.TryRead(destination.AsSpan(), moveRead: true);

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
            byte[] destination = new byte[4];

            // Act
            bool result = packet.TryRead(destination.AsSpan(), moveRead: true);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Read_WhenReadingBytesToByteBuffer_ShouldReturnOriginalValues()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte value = 42;
            packet.Write(value, true);
            packet.ReadPosition = 0;

            // Act
            byte result = packet.Read(moveRead: true);

            // Assert
            Assert.Equal(42, result);
        }

        [Fact]
        public void WriteAndRead_WhenUsingLittleEndian_ShouldBeConsistent()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) + sizeof(short));
            int intValue = 0x01020304;
            short shortValue = 0x0102;

            // Act
            packet.Write(intValue, false);
            packet.Write(shortValue, false);
            packet.ReadPosition = 0;
            int intResult = packet.Read<int>(false);
            short shortResult = packet.Read<short>(false);

            // Assert
            Assert.Equal(intValue, intResult);
            Assert.Equal(shortValue, shortResult);
        }

        [Fact]
        public void WriteAndRead_WhenUsingBigEndian_ShouldBeConsistent()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int) + sizeof(short));
            int intValue = 0x01020304;
            short shortValue = 0x0102;

            // Act
            packet.Write(intValue, true);
            packet.Write(shortValue, true);
            packet.ReadPosition = 0;
            int intResult = packet.Read<int>(true);
            short shortResult = packet.Read<short>(true);

            // Assert
            Assert.Equal(intValue, intResult);
            Assert.Equal(shortValue, shortResult);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingStringInBigEndian_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(256);
            string value = "Hello";

            // Act
            packet.Write(value, true);
            packet.ReadPosition = 0;
            string result = packet.ReadString(true);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingStringInLittleEndian_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(256);
            string value = "Test";

            // Act
            packet.Write(value, false);
            packet.ReadPosition = 0;
            string result = packet.ReadString(false);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void WriteAndRead_WhenWritingAndReadingBigInteger_ShouldReturnOriginalValue()
        {
            // Arrange
            Packet packet = new Packet(64);
            System.Numerics.BigInteger value = System.Numerics.BigInteger.Parse("12345678901234567890");

            // Act
            packet.Write(value, true);
            packet.ReadPosition = 0;
            int length = packet.Read<int>(true);
            byte[] bytes = new byte[length];
            packet.Read(bytes.AsSpan(), moveRead: true);
            System.Numerics.BigInteger result = new System.Numerics.BigInteger(bytes, isBigEndian: true);

            // Assert
            Assert.Equal(value, result);
        }

        [Fact]
        public void ReadString_WhenBufferHasInsufficientData_ShouldThrowInvalidOperationException()
        {
            // Arrange
            Packet packet = new Packet(1);
            packet.Write((byte)42, true);
            packet.ReadPosition = 0;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => packet.ReadString(true));
        }

        [Fact]
        public void TryRead_WhenReadingStringWithDeclaredLengthLongerThanAvailable_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(16);
            packet.Write(100, true);                // fake length prefix: claims 100 bytes
            byte[] data = [0x48, 0x65];             // only 2 bytes of actual content
            packet.Write(data.AsSpan(), moveWrite: true);
            packet.ReadPosition = 0;

            // Act
            bool result = packet.TryRead(true, out string? value, moveRead: true);

            // Assert
            Assert.False(result);
            Assert.Null(value);
        }

        [Fact]
        public void TryRead_WhenReadingStringWithInsufficientData_ShouldReturnFalse()
        {
            // Arrange
            Packet packet = new Packet(1);
            packet.Write((byte)42, true);
            packet.ReadPosition = 0;

            // Act
            bool result = packet.TryRead(true, out string? value, moveRead: true);

            // Assert
            Assert.False(result);
            Assert.Null(value);
        }

        [Fact]
        public void WriteAndRead_WhenWritingByteSpanWithoutMovingWritePosition_ShouldNotAdvanceWritePosition()
        {
            // Arrange
            Packet packet = new Packet(4);
            byte[] values = [1, 2, 3, 4];

            // Act
            int written = packet.Write(values.AsSpan(), moveWrite: false);

            // Assert
            Assert.Equal(4, written);
            Assert.Equal(0, packet.WritePosition);
        }

        [Fact]
        public void Read_WhenReadingWithMoveReadFalse_ShouldNotAdvanceReadPosition()
        {
            // Arrange
            Packet packet = new Packet(sizeof(int));
            packet.Write(42, true);
            packet.ReadPosition = 0;

            // Act
            int result = packet.Read<int>(true, moveRead: false);

            // Assert
            Assert.Equal(42, result);
            Assert.Equal(0, packet.ReadPosition);
        }
    }
}
