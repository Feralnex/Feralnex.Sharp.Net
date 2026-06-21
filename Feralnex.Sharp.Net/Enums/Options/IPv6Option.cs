using Feralnex.Sharp.Helpers;
using System;
using System.Collections.Concurrent;

namespace Feralnex.Sharp.Net.Enums
{
    public class IPv6Option
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<int> GetHopOptsIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetHdrInclIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetUnicastHopsIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMulticastIFIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMulticastHopsIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMulticastLoopIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetAddMembershipIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetDropMembershipIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetDontFragIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetPktInfoIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetHopLimitIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetChecksumIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetV6OnlyIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetUnicastIFIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRTHdrIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRecvRTHdrIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetTClassIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRecvTClassIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMTUDiscoverIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMTUIPv6Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRecvErrIPv6Option { get; }

        #endregion

        private static ConcurrentDictionary<int, IPv6Option> Cache { get; }

        public static IPv6Option HopOpts { get; }
        public static IPv6Option HdrIncl { get; }
        public static IPv6Option UnicastHops { get; }
        public static IPv6Option MulticastIF { get; }
        public static IPv6Option MulticastHops { get; }
        public static IPv6Option MulticastLoop { get; }
        public static IPv6Option AddMembership { get; }
        public static IPv6Option DropMembership { get; }
        public static IPv6Option DontFrag { get; }
        public static IPv6Option PktInfo { get; }
        public static IPv6Option HopLimit { get; }
        public static IPv6Option Checksum { get; }
        public static IPv6Option V6Only { get; }
        public static IPv6Option UnicastIF { get; }
        public static IPv6Option RTHdr { get; }
        public static IPv6Option RecvRTHdr { get; }
        public static IPv6Option TClass { get; }
        public static IPv6Option RecvTClass { get; }
        public static IPv6Option MTUDiscover { get; }
        public static IPv6Option MTU { get; }
        public static IPv6Option RecvErr { get; }

        private readonly int _value;
        private IPv6Option(int value) => _value = value;

        static unsafe IPv6Option()
        {
            nint getHopOptsIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetHopOptsIPv6Option));
            nint getHdrInclIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetHdrInclIPv6Option));
            nint getUnicastHopsIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetUnicastHopsIPv6Option));
            nint getMulticastIFIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetMulticastIFIPv6Option));
            nint getMulticastHopsIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetMulticastHopsIPv6Option));
            nint getMulticastLoopIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetMulticastLoopIPv6Option));
            nint getAddMembershipIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetAddMembershipIPv6Option));
            nint getDropMembershipIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetDropMembershipIPv6Option));
            nint getDontFragIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetDontFragIPv6Option));
            nint getPktInfoIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetPktInfoIPv6Option));
            nint getHopLimitIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetHopLimitIPv6Option));
            nint getChecksumIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetChecksumIPv6Option));
            nint getV6OnlyIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetV6OnlyIPv6Option));
            nint getUnicastIFIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetUnicastIFIPv6Option));
            nint getRTHdrIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetRTHdrIPv6Option));
            nint getRecvRTHdrIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetRecvRTHdrIPv6Option));
            nint getTClassIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetTClassIPv6Option));
            nint getRecvTClassIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetRecvTClassIPv6Option));
            nint getMTUDiscoverIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetMTUDiscoverIPv6Option));
            nint getMTUIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetMTUIPv6Option));
            nint getRecvErrIPv6OptionPointer = Library.GetExport(nameof(Net), nameof(GetRecvErrIPv6Option));

            GetHopOptsIPv6Option = (delegate* unmanaged[Cdecl]<int>)getHopOptsIPv6OptionPointer;
            GetHdrInclIPv6Option = (delegate* unmanaged[Cdecl]<int>)getHdrInclIPv6OptionPointer;
            GetUnicastHopsIPv6Option = (delegate* unmanaged[Cdecl]<int>)getUnicastHopsIPv6OptionPointer;
            GetMulticastIFIPv6Option = (delegate* unmanaged[Cdecl]<int>)getMulticastIFIPv6OptionPointer;
            GetMulticastHopsIPv6Option = (delegate* unmanaged[Cdecl]<int>)getMulticastHopsIPv6OptionPointer;
            GetMulticastLoopIPv6Option = (delegate* unmanaged[Cdecl]<int>)getMulticastLoopIPv6OptionPointer;
            GetAddMembershipIPv6Option = (delegate* unmanaged[Cdecl]<int>)getAddMembershipIPv6OptionPointer;
            GetDropMembershipIPv6Option = (delegate* unmanaged[Cdecl]<int>)getDropMembershipIPv6OptionPointer;
            GetDontFragIPv6Option = (delegate* unmanaged[Cdecl]<int>)getDontFragIPv6OptionPointer;
            GetPktInfoIPv6Option = (delegate* unmanaged[Cdecl]<int>)getPktInfoIPv6OptionPointer;
            GetHopLimitIPv6Option = (delegate* unmanaged[Cdecl]<int>)getHopLimitIPv6OptionPointer;
            GetChecksumIPv6Option = (delegate* unmanaged[Cdecl]<int>)getChecksumIPv6OptionPointer;
            GetV6OnlyIPv6Option = (delegate* unmanaged[Cdecl]<int>)getV6OnlyIPv6OptionPointer;
            GetUnicastIFIPv6Option = (delegate* unmanaged[Cdecl]<int>)getUnicastIFIPv6OptionPointer;
            GetRTHdrIPv6Option = (delegate* unmanaged[Cdecl]<int>)getRTHdrIPv6OptionPointer;
            GetRecvRTHdrIPv6Option = (delegate* unmanaged[Cdecl]<int>)getRecvRTHdrIPv6OptionPointer;
            GetTClassIPv6Option = (delegate* unmanaged[Cdecl]<int>)getTClassIPv6OptionPointer;
            GetRecvTClassIPv6Option = (delegate* unmanaged[Cdecl]<int>)getRecvTClassIPv6OptionPointer;
            GetMTUDiscoverIPv6Option = (delegate* unmanaged[Cdecl]<int>)getMTUDiscoverIPv6OptionPointer;
            GetMTUIPv6Option = (delegate* unmanaged[Cdecl]<int>)getMTUIPv6OptionPointer;
            GetRecvErrIPv6Option = (delegate* unmanaged[Cdecl]<int>)getRecvErrIPv6OptionPointer;

            HopOpts = new IPv6Option(GetHopOptsIPv6Option());
            HdrIncl = new IPv6Option(GetHdrInclIPv6Option());
            UnicastHops = new IPv6Option(GetUnicastHopsIPv6Option());
            MulticastIF = new IPv6Option(GetMulticastIFIPv6Option());
            MulticastHops = new IPv6Option(GetMulticastHopsIPv6Option());
            MulticastLoop = new IPv6Option(GetMulticastLoopIPv6Option());
            AddMembership = new IPv6Option(GetAddMembershipIPv6Option());
            DropMembership = new IPv6Option(GetDropMembershipIPv6Option());
            DontFrag = new IPv6Option(GetDontFragIPv6Option());
            PktInfo = new IPv6Option(GetPktInfoIPv6Option());
            HopLimit = new IPv6Option(GetHopLimitIPv6Option());
            Checksum = new IPv6Option(GetChecksumIPv6Option());
            V6Only = new IPv6Option(GetV6OnlyIPv6Option());
            UnicastIF = new IPv6Option(GetUnicastIFIPv6Option());
            RTHdr = new IPv6Option(GetRTHdrIPv6Option());
            RecvRTHdr = new IPv6Option(GetRecvRTHdrIPv6Option());
            TClass = new IPv6Option(GetTClassIPv6Option());
            RecvTClass = new IPv6Option(GetRecvTClassIPv6Option());
            MTUDiscover = new IPv6Option(GetMTUDiscoverIPv6Option());
            MTU = new IPv6Option(GetMTUIPv6Option());
            RecvErr = new IPv6Option(GetRecvErrIPv6Option());

            Cache = new ConcurrentDictionary<int, IPv6Option>();

            Cache.TryAdd(HopOpts, HopOpts);
            Cache.TryAdd(HdrIncl, HdrIncl);
            Cache.TryAdd(UnicastHops, UnicastHops);
            Cache.TryAdd(MulticastIF, MulticastIF);
            Cache.TryAdd(MulticastHops, MulticastHops);
            Cache.TryAdd(MulticastLoop, MulticastLoop);
            Cache.TryAdd(AddMembership, AddMembership);
            Cache.TryAdd(DropMembership, DropMembership);
            Cache.TryAdd(DontFrag, DontFrag);
            Cache.TryAdd(PktInfo, PktInfo);
            Cache.TryAdd(HopLimit, HopLimit);
            Cache.TryAdd(Checksum, Checksum);
            Cache.TryAdd(V6Only, V6Only);
            Cache.TryAdd(UnicastIF, UnicastIF);
            Cache.TryAdd(RTHdr, RTHdr);
            Cache.TryAdd(RecvRTHdr, RecvRTHdr);
            Cache.TryAdd(TClass, TClass);
            Cache.TryAdd(RecvTClass, RecvTClass);
            Cache.TryAdd(MTUDiscover, MTUDiscover);
            Cache.TryAdd(MTU, MTU);
            Cache.TryAdd(RecvErr, RecvErr);
        }

        public override string ToString() => _value.ToString();

        public static implicit operator int(IPv6Option option) => option._value;

        public static implicit operator IPv6Option(int value)
        {
            if (!Cache.TryGetValue(value, out IPv6Option? option))
                throw new InvalidCastException();

            return option;
        }
    }
}