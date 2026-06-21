using Feralnex.Sharp.Collections.Extensions;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Extensions;
using Feralnex.Sharp.Helpers;
using Feralnex.Sharp.Net.Exceptions;
using System;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class ReadOnlyIPv4EndPoint : ReadOnlyIPEndPoint
    {
        #region Platform specific information

        protected override int AddressFamilyOffset => IPv4EndPoint.Platform.AddressFamilyOffset;
        protected override int PortOffset => IPv4EndPoint.Platform.PortOffset;
        protected override int AddressOffset => IPv4EndPoint.Platform.AddressOffset;
        protected override int AddressSize => sizeof(uint);

        public override int MinimumSize => IPv4EndPoint.Platform.MinimumSize;
        public override int ContentAccessPosition => IPv4EndPoint.Platform.ContentAccessPosition;

        #endregion Platform specific information

        public static ReadOnlySpan<byte> Any => IPv4EndPoint.Any;
        public static ReadOnlySpan<byte> Loopback => IPv4EndPoint.Loopback;

        public override unsafe ReadOnlySpan<byte> Address
        {
            get => new ReadOnlySpan<byte>(Content + AddressOffset, AddressSize);
            protected set
            {
                uint address = value.ToValue<uint>();

                Pointer.DangerousInsert(Content, AddressOffset, address);
            }
        }

        public ReadOnlyIPv4EndPoint() : base(Enums.AddressFamily.IPv4) { }

        public ReadOnlyIPv4EndPoint(ushort port) : base(Enums.AddressFamily.IPv4)
        {
            Port = port;
        }

        public unsafe ReadOnlyIPv4EndPoint(uint address) : base(Enums.AddressFamily.IPv4)
        {
            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        public ReadOnlyIPv4EndPoint(ushort port, uint address) : this(address)
        {
            Port = port;
        }

        public unsafe ReadOnlyIPv4EndPoint(ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv4)
        {
            uint addressAsValue = address.ToValue<uint>();

            Pointer.DangerousInsert(Content, AddressOffset, addressAsValue);
        }

        public unsafe ReadOnlyIPv4EndPoint(ushort port, ReadOnlySpan<byte> address) : base(Enums.AddressFamily.IPv4)
        {
            uint addressAsValue = address.ToValue<uint>();

            Port = port;
            Pointer.DangerousInsert(Content, AddressOffset, addressAsValue);
        }

        public ReadOnlyIPv4EndPoint(IPv4EndPoint endPoint) : base(endPoint) { }

        private unsafe ReadOnlyIPv4EndPoint(ushort port, byte* addressPointer) : this(port)
        {
            uint address = Pointer.DangerousToUInt32(addressPointer, 0);

            Pointer.DangerousInsert(Content, AddressOffset, address);
        }

        public static unsafe bool TryCreate(string address, ushort port, out ReadOnlyIPv4EndPoint? endPoint, out Exception? exception)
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
            bool parsed = IPv4EndPoint.Platform.TryParseIPv4Address(nativeAddress, parsedAddress, &resultCode, &errorCode);
            bool wrongAddressFormat = resultCode == 0;

            if (parsed)
            {
                endPoint = new ReadOnlyIPv4EndPoint(port, parsedAddress);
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