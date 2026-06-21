using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Net.Communication
{
    public ref struct IncomingPacket
    {
        private readonly Packet _packet;

        public int ReadPosition
        {
            get => _packet.ReadPosition;
            set => _packet.ReadPosition = value;
        }

        public int Length => _packet.Length;

        public static implicit operator IncomingPacket(Packet packet)
            => new IncomingPacket(packet);

        public IncomingPacket(Packet packet)
        {
            _packet = packet;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Read(bool moveRead = true)
            => _packet.Read(moveRead);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRead(out byte value, bool moveRead = true)
            => _packet.TryRead(out value, moveRead);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TType Read<TType>(bool inBigEndian, bool moveRead = true)
            where TType : unmanaged
        {
            return _packet.Read<TType>(inBigEndian, moveRead);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRead<TType>(bool inBigEndian, out TType value, bool moveRead = true)
            where TType : unmanaged
        {
            return _packet.TryRead(inBigEndian, out value, moveRead);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ReadString(bool inBigEndian, bool moveRead = true)
            => _packet.ReadString(inBigEndian, moveRead);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRead(bool inBigEndian, out string? value, bool moveRead = true)
            => _packet.TryRead(inBigEndian, out value, moveRead);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Read(Span<byte> destination, bool moveRead = true)
            => _packet.Read(destination, moveRead);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRead(Span<byte> destination, bool moveRead = true)
            => _packet.TryRead(destination, moveRead);
    }
}