using Feralnex.Sharp.Collections.Extensions;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Extensions;
using Feralnex.Sharp.Helpers;
using Feralnex.Sharp.Net.Exceptions;
using System;

namespace Feralnex.Sharp.Net.EndPoints
{
    public class ReadOnlyIPv6EndPoint : ReadOnlyIPEndPoint
    {
        #region Platform specific information

        protected override int AddressFamilyOffset => IPv6EndPoint.Platform.AddressFamilyOffset;
        protected override int PortOffset => IPv6EndPoint.Platform.PortOffset;
        protected static int FlowInformationOffset => IPv6EndPoint.Platform.FlowInformationOffset;
        protected override int AddressOffset => IPv6EndPoint.Platform.AddressOffset;
        protected static int ScopeIdOffset => IPv6EndPoint.Platform.ScopeIdOffset;
        protected override int AddressSize => sizeof(decimal);

        public override int MinimumSize => IPv6EndPoint.Platform.MinimumSize;
        public override int ContentAccessPosition => IPv6EndPoint.Platform.ContentAccessPosition;

        #endregion Platform specific information

        public static ReadOnlySpan<byte> Any => IPv6EndPoint.Any;
        public static ReadOnlySpan<byte> Loopback => IPv6EndPoint.Loopback;

        public override unsafe ReadOnlySpan<byte> Address
        {
            get => new ReadOnlySpan<byte>(Content + AddressOffset, AddressSize);
            protected set
            {
                decimal address = value.ToValue<decimal>();

                Pointer.DangerousInsert(Content, AddressOffset, address);
            }
        }
        public unsafe uint FlowInformation
        {
            get => Pointer.DangerousToUInt32(Content, FlowInformationOffset, bigEndian: true);
            protected set => Pointer.DangerousInsert(Content, FlowInformationOffset, value, bigEndian: true);
        }
        public unsafe uint ScopeId
        {
            get => Pointer.DangerousToUInt32(Content, ScopeIdOffset, bigEndian: true);
            protected set => Pointer.DangerousInsert(Content, ScopeIdOffset, value, bigEndian: true);
        }

        public ReadOnlyIPv6EndPoint() : base(Enums.AddressFamily.IPv6) { }

        public ReadOnlyIPv6EndPoint(ushort port) : base(Enums.AddressFamily.IPv6)
        {
            Port = port;
        }

        public unsafe ReadOnlyIPv6EndPoint(decimal address) : base(Enums.AddressFamily.IPv6)
        {
            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        public ReadOnlyIPv6EndPoint(ushort port, decimal address) : this(address)
        {
            Port = port;
        }

        public unsafe ReadOnlyIPv6EndPoint(ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv6)
        {
            decimal addressAsValue = address.ToValue<decimal>();

            Pointer.DangerousInsert(Content, AddressOffset, addressAsValue);
        }

        public ReadOnlyIPv6EndPoint(ushort port, ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv6, port, address) { }

        public ReadOnlyIPv6EndPoint(IPv6EndPoint endPoint) : base(endPoint) { }

        private unsafe ReadOnlyIPv6EndPoint(ushort port, byte* addressPointer) : this(port)
        {
            decimal address = Pointer.DangerousToDecimal(addressPointer, 0);

            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        public static unsafe bool TryCreate(string address, ushort port, out ReadOnlyIPv6EndPoint? endPoint, out Exception? exception)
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
            bool parsed = IPv6EndPoint.Platform.TryParseIPv6Address(nativeAddress, parsedAddress, &resultCode, &errorCode);
            bool wrongAddressFormat = resultCode == 0;

            if (parsed)
            {
                endPoint = new ReadOnlyIPv6EndPoint(port, parsedAddress);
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
    }
}