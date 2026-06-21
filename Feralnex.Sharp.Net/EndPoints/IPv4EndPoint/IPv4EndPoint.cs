using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Collections.Extensions;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Extensions;
using Feralnex.Sharp.Helpers;
using Feralnex.Sharp.Net.Exceptions;
using System;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class IPv4EndPoint : IPEndPoint
    {
        #region Platform specific information

        protected override int AddressFamilyOffset => Platform.AddressFamilyOffset;
        protected override int PortOffset => Platform.PortOffset;
        protected override int AddressOffset => Platform.AddressOffset;
        protected override int AddressSize => sizeof(uint);

        public override int MinimumSize => Platform.MinimumSize;
        public override int ContentAccessPosition => Platform.ContentAccessPosition;

        #endregion Platform specific information

        private static readonly IPool<IPv4EndPoint> _pool;
        private static readonly byte[] _any;
        private static readonly byte[] _loopback;

        public static ReadOnlySpan<byte> Any => _any;
        public static ReadOnlySpan<byte> Loopback => _loopback;

        public override unsafe ReadOnlySpan<byte> Address
        {
            get => new ReadOnlySpan<byte>(Content + AddressOffset, AddressSize);
            set
            {
                uint address = value.ToValue<uint>();

                Pointer.DangerousInsert(Content, AddressOffset, address);
            }
        }

        public IPv4EndPoint() : base(Enums.AddressFamily.IPv4) { }

        public IPv4EndPoint(ushort port) : base(Enums.AddressFamily.IPv4)
        {
            Port = port;
        }

        public unsafe IPv4EndPoint(uint address) : base(Enums.AddressFamily.IPv4)
        {
            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        public IPv4EndPoint(ushort port, uint address) : this(address)
        {
            Port = port;
        }

        public unsafe IPv4EndPoint(ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv4)
        {
            uint addressAsValue = address.ToValue<uint>();

            Pointer.DangerousInsert(Content, AddressOffset, addressAsValue);
        }

        public unsafe IPv4EndPoint(ushort port, ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv4)
        {
            uint addressAsValue = address.ToValue<uint>();

            Port = port;
            Pointer.DangerousInsert(Content, AddressOffset, addressAsValue);
        }

        private unsafe IPv4EndPoint(ushort port, byte* addressPointer) : this(port)
        {
            uint address = Pointer.DangerousToUInt32(addressPointer, 0);

            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        static IPv4EndPoint()
        {
            uint any = 0x00000000;
            uint loopback = 0x7f000001;

            _any = any.ToBytes(bigEndian: true);
            _loopback = loopback.ToBytes(bigEndian: true);
            _pool = Pools.GetOrAdd(OnPoolMissing);
        }

        public static unsafe bool TryCreate(string address, ushort port, out IPv4EndPoint? endPoint, out Exception? exception)
        {
            if (string.IsNullOrEmpty(address))
            {
                endPoint = default;
                exception = new ArgumentNullException(nameof(address));

                return false;
            }

            sbyte* nativeAddress = stackalloc sbyte[address.Length + 1];
            byte* parsedAddress = stackalloc byte[sizeof(uint)];
            ReadOnlySpan<char> characters = address.AsSpan();
            characters.CopyTo(nativeAddress);

            int resultCode = default;
            int errorCode = default;
            bool parsed = Platform.TryParseIPv4Address(nativeAddress, parsedAddress, &resultCode, &errorCode);
            bool wrongAddressFormat = resultCode == 0;

            if (parsed)
            {
                endPoint = new IPv4EndPoint(port, parsedAddress);
                exception = default;
            }
            else
            {
                endPoint = default;

                if (wrongAddressFormat)
                    exception = new IPAddressFormatException(address);
                else
                    exception = PlatformException.FromCode(errorCode);
            }

            return parsed;
        }

        public override ReadOnlyIPv4EndPoint ToReadOnly()
            => new ReadOnlyIPv4EndPoint(this);

        public static IPv4EndPoint Acquire()
        {
            IPv4EndPoint endPoint = _pool.Acquire(OnEndPointMissing);
            endPoint.Port = 0;
            endPoint.Address = Any;

            return endPoint;
        }

        public override void Release()
            => _pool.Release(this);

        private static ConcurrentPool<IPv4EndPoint> OnPoolMissing()
            => new ConcurrentPool<IPv4EndPoint>();

        private static IPv4EndPoint OnEndPointMissing()
            => new IPv4EndPoint();
    }
}