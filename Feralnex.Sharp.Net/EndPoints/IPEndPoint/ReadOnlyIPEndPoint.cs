using Feralnex.Sharp.Helpers;
using System;

namespace Feralnex.Sharp.Net.EndPoints
{
    public abstract class ReadOnlyIPEndPoint : ReadOnlyEndPoint
    {
        #region Platform specific information

        protected abstract int PortOffset { get; }
        protected abstract int AddressOffset { get; }
        protected abstract int AddressSize { get; }

        #endregion

        public unsafe ushort Port
        {
            get => Pointer.DangerousToUInt16(Content, PortOffset, bigEndian: true);
            protected set => Pointer.DangerousInsert(Content, PortOffset, value, bigEndian: true);
        }
        public abstract ReadOnlySpan<byte> Address { get; protected set; }

        protected ReadOnlyIPEndPoint(ushort addressFamily) : base(addressFamily) { }

        protected ReadOnlyIPEndPoint(ushort addressFamily, ReadOnlySpan<byte> address) : base(addressFamily)
        {
            Address = address;
        }

        protected ReadOnlyIPEndPoint(ushort addressFamily, ushort port, ReadOnlySpan<byte> address) : base(addressFamily)
        {
            Port = port;
            Address = address;
        }

        protected ReadOnlyIPEndPoint(IPEndPoint endPoint) : base(endPoint) { }
    }
}