using Feralnex.Sharp.Helpers;
using System;
using System.Collections.Concurrent;

namespace Feralnex.Sharp.Net.Enums
{
    public class ProtocolType
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetSocketProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetICMPProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIGMPProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPv4Protocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetTCPProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetPUPProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetUDPProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIDPProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPv6Protocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPv6RoutingHeaderProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPv6FragmentHeaderProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPSecEncapsulatingSecurityPayloadProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPSecAuthenticationHeaderProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetICMPv6Protocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPv6NoNextHeaderProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetIPv6DestinationOptionsProtocol { get; }
        private static unsafe delegate* unmanaged[Cdecl]<ushort> GetRAWProtocol { get; }

        #endregion Platform specific information

        private static ConcurrentDictionary<int, ProtocolType> Cache { get; }

        public static ProtocolType Socket { get; }
        public static ProtocolType IP { get; }
        public static ProtocolType ICMP { get; }
        public static ProtocolType IGMP { get; }
        public static ProtocolType IPv4 { get; }
        public static ProtocolType TCP { get; }
        public static ProtocolType PUP { get; }
        public static ProtocolType UDP { get; }
        public static ProtocolType IDP { get; }
        public static ProtocolType IPv6 { get; }
        public static ProtocolType StreamIPv6RoutingHeader { get; }
        public static ProtocolType IPv6FragmentHeader { get; }
        public static ProtocolType IPSecEncapsulatingSecurityPayload { get; }
        public static ProtocolType IPSecAuthenticationHeader { get; }
        public static ProtocolType ICMPv6 { get; }
        public static ProtocolType IPv6NoNextHeader { get; }
        public static ProtocolType IPv6DestinationOptions { get; }
        public static ProtocolType RAW { get; }

		private readonly int _value;

        private ProtocolType(int value)
            => _value = value;

        static unsafe ProtocolType()
        {
            nint getSocketProtocolPointer = Library.GetExport(nameof(Net), nameof(GetSocketProtocol));
            nint getIPProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPProtocol));
            nint getICMPProtocolPointer = Library.GetExport(nameof(Net), nameof(GetICMPProtocol));
            nint getIGMPProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIGMPProtocol));
            nint getIPv4ProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPv4Protocol));
            nint getTCPProtocolPointer = Library.GetExport(nameof(Net), nameof(GetTCPProtocol));
            nint getPUPProtocolPointer = Library.GetExport(nameof(Net), nameof(GetPUPProtocol));
            nint getUDPProtocolPointer = Library.GetExport(nameof(Net), nameof(GetUDPProtocol));
            nint getIDPProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIDPProtocol));
            nint getIPv6ProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPv6Protocol));
            nint getIPv6RoutingHeaderProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPv6RoutingHeaderProtocol));
            nint getIPv6FragmentHeaderProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPv6FragmentHeaderProtocol));
            nint getIPSecEncapsulatingSecurityPayloadProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPSecEncapsulatingSecurityPayloadProtocol));
            nint getIPSecAuthenticationHeaderProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPSecAuthenticationHeaderProtocol));
            nint getICMPv6ProtocolPointer = Library.GetExport(nameof(Net), nameof(GetICMPv6Protocol));
            nint getIPv6NoNextHeaderProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPv6NoNextHeaderProtocol));
            nint getIPv6DestinationOptionsProtocolPointer = Library.GetExport(nameof(Net), nameof(GetIPv6DestinationOptionsProtocol));
            nint getRAWProtocolPointer = Library.GetExport(nameof(Net), nameof(GetRAWProtocol));

            GetSocketProtocol = (delegate* unmanaged[Cdecl]<ushort>)getSocketProtocolPointer;
            GetIPProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIPProtocolPointer;
            GetICMPProtocol = (delegate* unmanaged[Cdecl]<ushort>)getICMPProtocolPointer;
            GetIGMPProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIGMPProtocolPointer;
            GetIPv4Protocol = (delegate* unmanaged[Cdecl]<ushort>)getIPv4ProtocolPointer;
            GetTCPProtocol = (delegate* unmanaged[Cdecl]<ushort>)getTCPProtocolPointer;
            GetPUPProtocol = (delegate* unmanaged[Cdecl]<ushort>)getPUPProtocolPointer;
            GetUDPProtocol = (delegate* unmanaged[Cdecl]<ushort>)getUDPProtocolPointer;
            GetIDPProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIDPProtocolPointer;
            GetIPv6Protocol = (delegate* unmanaged[Cdecl]<ushort>)getIPv6ProtocolPointer;
            GetIPv6RoutingHeaderProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIPv6RoutingHeaderProtocolPointer;
            GetIPv6FragmentHeaderProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIPv6FragmentHeaderProtocolPointer;
            GetIPSecEncapsulatingSecurityPayloadProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIPSecEncapsulatingSecurityPayloadProtocolPointer;
            GetIPSecAuthenticationHeaderProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIPSecAuthenticationHeaderProtocolPointer;
            GetICMPv6Protocol = (delegate* unmanaged[Cdecl]<ushort>)getICMPv6ProtocolPointer;
            GetIPv6NoNextHeaderProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIPv6NoNextHeaderProtocolPointer;
            GetIPv6DestinationOptionsProtocol = (delegate* unmanaged[Cdecl]<ushort>)getIPv6DestinationOptionsProtocolPointer;
            GetRAWProtocol = (delegate* unmanaged[Cdecl]<ushort>)getRAWProtocolPointer;

            Socket = new ProtocolType(GetSocketProtocol());
            IP = new ProtocolType(GetIPProtocol());
            ICMP = new ProtocolType(GetICMPProtocol());
            IGMP = new ProtocolType(GetIGMPProtocol());
            IPv4 = new ProtocolType(GetIPv4Protocol());
            TCP = new ProtocolType(GetTCPProtocol());
            PUP = new ProtocolType(GetPUPProtocol());
            UDP = new ProtocolType(GetUDPProtocol());
            IDP = new ProtocolType(GetIDPProtocol());
            IPv6 = new ProtocolType(GetIPv6Protocol());
            StreamIPv6RoutingHeader = new ProtocolType(GetIPv6RoutingHeaderProtocol());
            IPv6FragmentHeader = new ProtocolType(GetIPv6FragmentHeaderProtocol());
            IPSecEncapsulatingSecurityPayload = new ProtocolType(GetIPSecEncapsulatingSecurityPayloadProtocol());
            IPSecAuthenticationHeader = new ProtocolType(GetIPSecAuthenticationHeaderProtocol());
            ICMPv6 = new ProtocolType(GetICMPv6Protocol());
            IPv6NoNextHeader = new ProtocolType(GetIPv6NoNextHeaderProtocol());
            IPv6DestinationOptions = new ProtocolType(GetIPv6DestinationOptionsProtocol());
            RAW = new ProtocolType(GetRAWProtocol());

            Cache = new ConcurrentDictionary<int, ProtocolType>();
            Cache.TryAdd(Socket, Socket);
            Cache.TryAdd(IP, IP);
            Cache.TryAdd(ICMP, ICMP);
            Cache.TryAdd(IGMP, IGMP);
            Cache.TryAdd(IPv4, IPv4);
            Cache.TryAdd(TCP, TCP);
            Cache.TryAdd(PUP, PUP);
            Cache.TryAdd(UDP, UDP);
            Cache.TryAdd(IDP, IDP);
            Cache.TryAdd(IPv6, IPv6);
            Cache.TryAdd(StreamIPv6RoutingHeader, StreamIPv6RoutingHeader);
            Cache.TryAdd(IPv6FragmentHeader, IPv6FragmentHeader);
            Cache.TryAdd(IPSecEncapsulatingSecurityPayload, IPSecEncapsulatingSecurityPayload);
            Cache.TryAdd(IPSecAuthenticationHeader, IPSecAuthenticationHeader);
            Cache.TryAdd(ICMPv6, ICMPv6);
            Cache.TryAdd(IPv6NoNextHeader, IPv6NoNextHeader);
            Cache.TryAdd(IPv6DestinationOptions, IPv6DestinationOptions);
            Cache.TryAdd(RAW, RAW);
        }

        public static implicit operator int(ProtocolType protocolType)
            => protocolType._value;

        public static implicit operator ProtocolType(int value)
        {
            if (!Cache.TryGetValue(value, out ProtocolType? protocolType))
                throw new InvalidCastException();

            return protocolType;
        }
    }
}
