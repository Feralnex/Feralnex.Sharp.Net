using CommunityToolkit.HighPerformance;
using Feralnex.Sharp.Extensions;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Net.Communication
{
    public class Packet
    {
        private byte[] _buffer;
        private int _readPosition;
        private int _writePosition;

        public int ReadPosition
        {
            get => _readPosition;
            set => _readPosition = value;
        }
        public int WritePosition
        {
            get => _writePosition;
            set => _writePosition = value;
        }

        public int Length { get; set; }

        public byte[] Buffer => _buffer;

        public Packet(int size)
        {
            _buffer = new byte[size];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Write<TType>(TType value, bool inBigEndian, bool moveWrite = true)
            where TType : unmanaged
        {
            Span<byte> encodedValue = value.AsBytes(inBigEndian, out _);

            return Write(encodedValue, moveWrite);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Write(string value, bool inBigEndian, bool moveWrite = true)
        {
            ReadOnlySpan<byte> bytes = value.AsBytes();

            if (inBigEndian)
            {
                Span<byte> reversedBytes = stackalloc byte[bytes.Length];

                bytes.CopyTo(reversedBytes);
                reversedBytes.Reverse();

                return Write(reversedBytes.Length, inBigEndian, moveWrite) + Write(reversedBytes, moveWrite);
            }

            return Write(bytes.Length, inBigEndian, moveWrite) + Write(bytes, moveWrite);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Write(BigInteger value, bool inBigEndian, bool moveWrite = true)
        {
            int valueLengthInBytes = value.GetByteCount();
            Span<byte> bytes = stackalloc byte[valueLengthInBytes];

            value.TryWriteBytes(bytes, out _, isBigEndian: inBigEndian);

            return Write(valueLengthInBytes, inBigEndian, moveWrite) + Write(bytes, moveWrite);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Write(ReadOnlySpan<byte> values, bool moveWrite = true)
        {
            byte[] payload = _buffer;
            int writePosition = _writePosition;
            int payloadLength = _buffer.Length;
            int length = values.Length;
            int availableSpace = payloadLength - writePosition;

            if (length > availableSpace)
                throw new IndexOutOfRangeException();

            Span<byte> destination = new Span<byte>(payload, writePosition, availableSpace);

            values.CopyTo(destination);

            if (moveWrite)
                _writePosition = writePosition + length;

            return length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Write(ReadOnlySpan<byte> values, int length, bool moveWrite = true)
        {
            byte[] payload = _buffer;
            int writePosition = _writePosition;
            int payloadLength = _buffer.Length;
            int availableSpace = payloadLength - writePosition;

            if (length >= availableSpace)
                throw new IndexOutOfRangeException();

            Span<byte> destination = new Span<byte>(payload, writePosition, availableSpace);
            ReadOnlySpan<byte> span = values[..length];

            span.CopyTo(destination);

            if (moveWrite)
                _writePosition = writePosition + length;

            return length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Write(ReadOnlySpan<byte> values, int startIndex, int length, bool moveWrite = true)
        {
            byte[] payload = _buffer;
            int writePosition = _writePosition;
            int payloadLength = _buffer.Length;
            int availableSpace = payloadLength - writePosition;

            if (length >= availableSpace)
                throw new IndexOutOfRangeException();

            Span<byte> destination = new Span<byte>(payload, writePosition, availableSpace);
            ReadOnlySpan<byte> span = values[startIndex..length];

            span.CopyTo(destination);

            if (moveWrite)
                _writePosition = writePosition + length;

            return length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Read(bool moveRead = true)
        {
            if (!TryRead(out byte value, moveRead))
                throw new IndexOutOfRangeException();

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRead(out byte value, bool moveRead = true)
        {
            int readPosition = _readPosition;
            int writePosition = _writePosition;
            int readLength = writePosition - readPosition;

            if (readLength <= 0)
            {
                value = default;
                return false;
            }

            value = _buffer.DangerousGetReferenceAt(readPosition);

            if (moveRead)
                _readPosition = readPosition + 1;

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TType Read<TType>(bool inBigEndian, bool moveRead = true)
            where TType : unmanaged
        {
            if (!TryRead(inBigEndian, out TType value, moveRead))
                throw new IndexOutOfRangeException();

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRead<TType>(bool inBigEndian, out TType value, bool moveRead = true)
            where TType : unmanaged
        {
            int readPosition = _readPosition;
            int writePosition = _writePosition;
            int readLength = writePosition - readPosition;
            int size = TypeCache<TType>.Size;

            if (readLength < size)
            {
                value = default;
                return false;
            }

            value = _buffer.DangerousToValue<TType>(readPosition, inBigEndian);

            if (moveRead)
                _readPosition = readPosition + size;

            return true;
        }

        public string ReadString(bool inBigEndian, bool moveRead = true)
        {
            if (!TryRead(inBigEndian, out string? value, moveRead))
                throw new InvalidOperationException();

            return value!;
        }

        public bool TryRead(bool inBigEndian, out string? value, bool moveRead = true)
        {
            byte[] payload = _buffer;
            int readPosition = _readPosition;
            int writePosition = _writePosition;
            int readLength = writePosition - readPosition;
            int lengthSize = sizeof(int);

            if (readLength < lengthSize)
            {
                value = default;
                return false;
            }

            int length = payload.ToValue<int>(readPosition, inBigEndian);
            readLength -= lengthSize;

            if (length <= readLength)
            {
                int originalRead = readPosition;

                readPosition += lengthSize;
                value = Read(readPosition, length, inBigEndian);

                if (moveRead)
                    _readPosition = originalRead + lengthSize + length;

                return true;
            }

            value = default;
            return false;
        }

        public void Read(Span<byte> destination, bool moveRead = true)
        {
            if (!TryRead(destination, moveRead))
                throw new IndexOutOfRangeException();
        }

        public bool TryRead(Span<byte> destination, bool moveRead = true)
        {
            int readPosition = _readPosition;
            int writePosition = _writePosition;
            int readLength = writePosition - readPosition;
            int length = destination.Length;

            if (readLength < length)
                return false;

            Span<byte> source = new Span<byte>(_buffer, readPosition, length);

            source.CopyTo(destination);

            if (moveRead)
                _readPosition = readPosition + length;

            return true;
        }

        private string Read(int readPosition, int length, bool inBigEndian)
        {
            Span<byte> source = new Span<byte>(_buffer, readPosition, length);
            Span<byte> destination = stackalloc byte[length];

            source.CopyTo(destination);

            if (inBigEndian)
                destination.Reverse();

            ReadOnlySpan<char> characters = MemoryMarshal.Cast<byte, char>(destination);

            return new string(characters);
        }
    }
}