using Feralnex.Sharp.Helpers;
using System;
using System.Collections.Concurrent;

namespace Feralnex.Sharp.Net.Enums
{
    public class IPv4Option
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<int> GetOptionsIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetHdrInclIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetTOSIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetTTLIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMulticastIFIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMulticastTTLIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMulticastLoopIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetAddMembershipIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetDropMembershipIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetAddSourceMembershipIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetDropSourceMembershipIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetBlockSourceIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetUnblockSourceIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetPktInfoIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRecvTTLIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetUnicastIFIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRecvTOSIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMTUDiscoverIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetMTUIPv4Option { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRecvErrIPv4Option { get; }

        #endregion Platform specific information

        private static ConcurrentDictionary<int, IPv4Option> Cache { get; }

        public static IPv4Option Options { get; }
        public static IPv4Option HdrIncl { get; }
        public static IPv4Option TOS { get; }
        public static IPv4Option TTL { get; }
        public static IPv4Option MulticastIF { get; }
        public static IPv4Option MulticastTTL { get; }
        public static IPv4Option MulticastLoop { get; }
        public static IPv4Option AddMembership { get; }
        public static IPv4Option DropMembership { get; }
        public static IPv4Option AddSourceMembership { get; }
        public static IPv4Option DropSourceMembership { get; }
        public static IPv4Option BlockSource { get; }
        public static IPv4Option UnblockSource { get; }
        public static IPv4Option PktInfo { get; }
        public static IPv4Option RecvTTL { get; }
        public static IPv4Option UnicastIF { get; }
        public static IPv4Option RecvTOS { get; }
        public static IPv4Option MTUDiscover { get; }
        public static IPv4Option MTU { get; }
        public static IPv4Option RecvErr { get; }

        private readonly int _value;

        private IPv4Option(int value)
            => _value = value;

        static unsafe IPv4Option()
        {
            nint getOptionsIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetOptionsIPv4Option));
            nint getHdrInclIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetHdrInclIPv4Option));
            nint getTOSIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetTOSIPv4Option));
            nint getTTLIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetTTLIPv4Option));
            nint getMulticastIFIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetMulticastIFIPv4Option));
            nint getMulticastTTLIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetMulticastTTLIPv4Option));
            nint getMulticastLoopIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetMulticastLoopIPv4Option));
            nint getAddMembershipIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetAddMembershipIPv4Option));
            nint getDropMembershipIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetDropMembershipIPv4Option));
            nint getAddSourceMembershipIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetAddSourceMembershipIPv4Option));
            nint getDropSourceMembershipIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetDropSourceMembershipIPv4Option));
            nint getBlockSourceIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetBlockSourceIPv4Option));
            nint getUnblockSourceIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetUnblockSourceIPv4Option));
            nint getPktInfoIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetPktInfoIPv4Option));
            nint getRecvTTLIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetRecvTTLIPv4Option));
            nint getUnicastIFIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetUnicastIFIPv4Option));
            nint getRecvTOSIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetRecvTOSIPv4Option));
            nint getMTUDiscoverIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetMTUDiscoverIPv4Option));
            nint getMTUIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetMTUIPv4Option));
            nint getRecvErrIPv4OptionPointer = Library.GetExport(nameof(Net), nameof(GetRecvErrIPv4Option));

            GetOptionsIPv4Option = (delegate* unmanaged[Cdecl]<int>)getOptionsIPv4OptionPointer;
            GetHdrInclIPv4Option = (delegate* unmanaged[Cdecl]<int>)getHdrInclIPv4OptionPointer;
            GetTOSIPv4Option = (delegate* unmanaged[Cdecl]<int>)getTOSIPv4OptionPointer;
            GetTTLIPv4Option = (delegate* unmanaged[Cdecl]<int>)getTTLIPv4OptionPointer;
            GetMulticastIFIPv4Option = (delegate* unmanaged[Cdecl]<int>)getMulticastIFIPv4OptionPointer;
            GetMulticastTTLIPv4Option = (delegate* unmanaged[Cdecl]<int>)getMulticastTTLIPv4OptionPointer;
            GetMulticastLoopIPv4Option = (delegate* unmanaged[Cdecl]<int>)getMulticastLoopIPv4OptionPointer;
            GetAddMembershipIPv4Option = (delegate* unmanaged[Cdecl]<int>)getAddMembershipIPv4OptionPointer;
            GetDropMembershipIPv4Option = (delegate* unmanaged[Cdecl]<int>)getDropMembershipIPv4OptionPointer;
            GetAddSourceMembershipIPv4Option = (delegate* unmanaged[Cdecl]<int>)getAddSourceMembershipIPv4OptionPointer;
            GetDropSourceMembershipIPv4Option = (delegate* unmanaged[Cdecl]<int>)getDropSourceMembershipIPv4OptionPointer;
            GetBlockSourceIPv4Option = (delegate* unmanaged[Cdecl]<int>)getBlockSourceIPv4OptionPointer;
            GetUnblockSourceIPv4Option = (delegate* unmanaged[Cdecl]<int>)getUnblockSourceIPv4OptionPointer;
            GetPktInfoIPv4Option = (delegate* unmanaged[Cdecl]<int>)getPktInfoIPv4OptionPointer;
            GetRecvTTLIPv4Option = (delegate* unmanaged[Cdecl]<int>)getRecvTTLIPv4OptionPointer;
            GetUnicastIFIPv4Option = (delegate* unmanaged[Cdecl]<int>)getUnicastIFIPv4OptionPointer;
            GetRecvTOSIPv4Option = (delegate* unmanaged[Cdecl]<int>)getRecvTOSIPv4OptionPointer;
            GetMTUDiscoverIPv4Option = (delegate* unmanaged[Cdecl]<int>)getMTUDiscoverIPv4OptionPointer;
            GetMTUIPv4Option = (delegate* unmanaged[Cdecl]<int>)getMTUIPv4OptionPointer;
            GetRecvErrIPv4Option = (delegate* unmanaged[Cdecl]<int>)getRecvErrIPv4OptionPointer;

            Options = new IPv4Option(GetOptionsIPv4Option());
            HdrIncl = new IPv4Option(GetHdrInclIPv4Option());
            TOS = new IPv4Option(GetTOSIPv4Option());
            TTL = new IPv4Option(GetTTLIPv4Option());
            MulticastIF = new IPv4Option(GetMulticastIFIPv4Option());
            MulticastTTL = new IPv4Option(GetMulticastTTLIPv4Option());
            MulticastLoop = new IPv4Option(GetMulticastLoopIPv4Option());
            AddMembership = new IPv4Option(GetAddMembershipIPv4Option());
            DropMembership = new IPv4Option(GetDropMembershipIPv4Option());
            AddSourceMembership = new IPv4Option(GetAddSourceMembershipIPv4Option());
            DropSourceMembership = new IPv4Option(GetDropSourceMembershipIPv4Option());
            BlockSource= new IPv4Option(GetBlockSourceIPv4Option());
            UnblockSource= new IPv4Option(GetUnblockSourceIPv4Option());
            PktInfo = new IPv4Option(GetPktInfoIPv4Option());
            RecvTTL = new IPv4Option(GetRecvTTLIPv4Option());
            UnicastIF = new IPv4Option(GetUnicastIFIPv4Option());
            RecvTOS = new IPv4Option(GetRecvTOSIPv4Option());
            MTUDiscover = new IPv4Option(GetMTUDiscoverIPv4Option());
            MTU = new IPv4Option(GetMTUIPv4Option());
            RecvErr = new IPv4Option(GetRecvErrIPv4Option());

            Cache = new ConcurrentDictionary<int, IPv4Option>();
            Cache.TryAdd(Options, Options);
            Cache.TryAdd(HdrIncl, HdrIncl);
            Cache.TryAdd(TOS, TOS);
            Cache.TryAdd(TTL, TTL);
            Cache.TryAdd(MulticastIF, MulticastIF);
            Cache.TryAdd(MulticastTTL, MulticastTTL);
            Cache.TryAdd(MulticastLoop, MulticastLoop);
            Cache.TryAdd(AddMembership, AddMembership);
            Cache.TryAdd(DropMembership, DropMembership);
            Cache.TryAdd(AddSourceMembership, AddSourceMembership);
            Cache.TryAdd(DropSourceMembership, DropSourceMembership);
            Cache.TryAdd(BlockSource, BlockSource);
            Cache.TryAdd(UnblockSource, UnblockSource);
            Cache.TryAdd(PktInfo, PktInfo);
            Cache.TryAdd(RecvTTL, RecvTTL);
            Cache.TryAdd(UnicastIF, UnicastIF);
            Cache.TryAdd(RecvTOS, RecvTOS);
            Cache.TryAdd(MTUDiscover, MTUDiscover);
            Cache.TryAdd(MTU, MTU);
            Cache.TryAdd(RecvErr, RecvErr);
        }

        public override string ToString()
            => _value.ToString();

        public static implicit operator int(IPv4Option option)
            => option._value;

        public static implicit operator IPv4Option(int value)
        {
            if (!Cache.TryGetValue(value, out IPv4Option? option))
                throw new InvalidCastException();

            return option;
        }
    }
}
