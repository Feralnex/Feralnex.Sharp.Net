using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Collections.Extensions;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Extensions;
using Feralnex.Sharp.Helpers;
using Feralnex.Sharp.Net.Exceptions;
using System;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class IPv6EndPoint : IPEndPoint
    {
        #region Platform specific information

        protected override int AddressFamilyOffset => Platform.AddressFamilyOffset;
        protected override int PortOffset => Platform.PortOffset;
        protected static int FlowInformationOffset => Platform.FlowInformationOffset;
        protected override int AddressOffset => Platform.AddressOffset;
        protected static int ScopeIdOffset => Platform.ScopeIdOffset;
        protected override int AddressSize => sizeof(decimal);

        public override int MinimumSize => Platform.MinimumSize;
        public override int ContentAccessPosition => Platform.ContentAccessPosition;

        #endregion Platform specific information

        private static readonly IPool<IPv6EndPoint> _pool;
        private static readonly byte[] _any;
        private static readonly byte[] _loopback;

        public static ReadOnlySpan<byte> Any => _any;
        public static ReadOnlySpan<byte> Loopback => _loopback;

        public override unsafe ReadOnlySpan<byte> Address
        {
            get => new ReadOnlySpan<byte>(Content + AddressOffset, AddressSize);
            set
            {
                decimal address = value.ToValue<decimal>();

                Pointer.DangerousInsert(Content, AddressOffset, address);
            }
        }
        public unsafe uint FlowInformation
        {
            get => Pointer.DangerousToUInt32(Content, FlowInformationOffset, bigEndian: true);
            set => Pointer.DangerousInsert(Content, FlowInformationOffset, value, bigEndian: true);
        }
        public unsafe uint ScopeId
        {
            get => Pointer.DangerousToUInt32(Content, ScopeIdOffset, bigEndian: true);
            set => Pointer.DangerousInsert(Content, ScopeIdOffset, value, bigEndian: true);
        }

        public IPv6EndPoint() : base(Enums.AddressFamily.IPv6) { }

        public IPv6EndPoint(ushort port) : base(Enums.AddressFamily.IPv6)
        {
            Port = port;
        }

        public unsafe IPv6EndPoint(decimal address) : base(Enums.AddressFamily.IPv6)
        {
            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        public IPv6EndPoint(ushort port, decimal address) : this(address)
        {
            Port = port;
        }

        public unsafe IPv6EndPoint(ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv6)
        {
            decimal addressAsValue = address.ToValue<decimal>();

            Pointer.DangerousInsert(Content, AddressOffset, addressAsValue);
        }

        public IPv6EndPoint(ushort port, ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv6, port, address) { }

        private unsafe IPv6EndPoint(ushort port, byte* addressPointer) : this(port)
        {
            decimal address = Pointer.DangerousToDecimal(addressPointer, 0);

            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        static IPv6EndPoint()
        {
            _pool = Pools.GetOrAdd(OnPoolMissing);
            _any = [0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00];
            _loopback = [0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01];
        }

        public static unsafe bool TryCreate(string address, ushort port, out IPv6EndPoint? endPoint, out Exception? exception)
        {
            if (string.IsNullOrEmpty(address))
            {
                endPoint = default;
                exception = new ArgumentNullException(nameof(address));

                return false;
            }

            sbyte* nativeAddress = stackalloc sbyte[address.Length + 1];
            byte* parsedAddress = stackalloc byte[sizeof(decimal)];
            ReadOnlySpan<char> characters = address.AsSpan();
            characters.CopyTo(nativeAddress);

            int resultCode = default;
            int errorCode = default;
            bool parsed = Platform.TryParseIPv6Address(nativeAddress, parsedAddress, &resultCode, &errorCode);
            bool wrongAddressFormat = resultCode == 0;

            if (parsed)
            {
                endPoint = new IPv6EndPoint(port, parsedAddress);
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

        public static IPv6EndPoint Acquire()
        {
            IPv6EndPoint endPoint = _pool.Acquire(OnEndPointMissing);
            endPoint.Port = 0;
            endPoint.Address = Any;
            endPoint.FlowInformation = 0;
            endPoint.ScopeId = 0;

            return endPoint;
        }

        public static void Release(IPv6EndPoint endPoint)
            => _pool.Release(endPoint);

        public override ReadOnlyIPv6EndPoint ToReadOnly()
            => new ReadOnlyIPv6EndPoint(this);

        private static ConcurrentPool<IPv6EndPoint> OnPoolMissing()
            => new ConcurrentPool<IPv6EndPoint>();

        private static IPv6EndPoint OnEndPointMissing()
            => new IPv6EndPoint();
    }
}