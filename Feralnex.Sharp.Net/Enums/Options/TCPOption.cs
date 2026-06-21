using Feralnex.Sharp.Helpers;
using System;
using System.Collections.Concurrent;

namespace Feralnex.Sharp.Net.Enums
{
    public class TCPOption
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<int> GetNoDelayTCPOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetKeepAliveTCPOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetKeepCntTCPOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetKeepIntvlTCPOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetFastOpenTCPOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetTimestampTCPOption { get; }

        #endregion

        private static ConcurrentDictionary<int, TCPOption> Cache { get; }

        public static TCPOption NoDelay { get; }
        public static TCPOption KeepAlive { get; }
        public static TCPOption KeepCnt { get; }
        public static TCPOption KeepIntvl { get; }
        public static TCPOption FastOpen { get; }
        public static TCPOption Timestamp { get; }

        private readonly int _value;
        private TCPOption(int value) => _value = value;

        static unsafe TCPOption()
        {
            nint getNoDelayTCPOptionPointer = Library.GetExport(nameof(Net), nameof(GetNoDelayTCPOption));
            nint getKeepAliveTCPOptionPointer = Library.GetExport(nameof(Net), nameof(GetKeepAliveTCPOption));
            nint getKeepCntTCPOptionPointer = Library.GetExport(nameof(Net), nameof(GetKeepCntTCPOption));
            nint getKeepIntvlTCPOptionPointer = Library.GetExport(nameof(Net), nameof(GetKeepIntvlTCPOption));
            nint getFastOpenTCPOptionPointer = Library.GetExport(nameof(Net), nameof(GetFastOpenTCPOption));
            nint getTimestampTCPOptionPointer = Library.GetExport(nameof(Net), nameof(GetTimestampTCPOption));

            GetNoDelayTCPOption = (delegate* unmanaged[Cdecl]<int>)getNoDelayTCPOptionPointer;
            GetKeepAliveTCPOption = (delegate* unmanaged[Cdecl]<int>)getKeepAliveTCPOptionPointer;
            GetKeepCntTCPOption = (delegate* unmanaged[Cdecl]<int>)getKeepCntTCPOptionPointer;
            GetKeepIntvlTCPOption = (delegate* unmanaged[Cdecl]<int>)getKeepIntvlTCPOptionPointer;
            GetFastOpenTCPOption = (delegate* unmanaged[Cdecl]<int>)getFastOpenTCPOptionPointer;
            GetTimestampTCPOption = (delegate* unmanaged[Cdecl]<int>)getTimestampTCPOptionPointer;

            NoDelay = new TCPOption(GetNoDelayTCPOption());
            KeepAlive = new TCPOption(GetKeepAliveTCPOption());
            KeepCnt = new TCPOption(GetKeepCntTCPOption());
            KeepIntvl = new TCPOption(GetKeepIntvlTCPOption());
            FastOpen = new TCPOption(GetFastOpenTCPOption());
            Timestamp = new TCPOption(GetTimestampTCPOption());

            Cache = new ConcurrentDictionary<int, TCPOption>();

            Cache.TryAdd(NoDelay, NoDelay);
            Cache.TryAdd(KeepAlive, KeepAlive);
            Cache.TryAdd(KeepCnt, KeepCnt);
            Cache.TryAdd(KeepIntvl, KeepIntvl);
            Cache.TryAdd(FastOpen, FastOpen);
            Cache.TryAdd(Timestamp, Timestamp);
        }

        public override string ToString() => _value.ToString();

        public static implicit operator int(TCPOption option) => option._value;

        public static implicit operator TCPOption(int value)
        {
            if (!Cache.TryGetValue(value, out TCPOption? option))
                throw new InvalidCastException();

            return option;
        }
    }
}