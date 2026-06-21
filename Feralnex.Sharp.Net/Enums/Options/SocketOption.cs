using Feralnex.Sharp.Helpers;
using System;
using System.Collections.Concurrent;

namespace Feralnex.Sharp.Net.Enums
{
    public class SocketOption
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<int> GetDebugSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetAcceptConnSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetReuseAddrSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetKeepAliveSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetDontRouteSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetBroadcastSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetLingerSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetOOBInlineSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetSndBufSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRcvBufSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetSndLoWatSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRcvLoWatSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetSndTimeoSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetRcvTimeoSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetErrorSocketOption { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetTypeSocketOption { get; }

        #endregion

        private static ConcurrentDictionary<int, SocketOption> Cache { get; }

        public static SocketOption Debug { get; }
        public static SocketOption AcceptConn { get; }
        public static SocketOption ReuseAddr { get; }
        public static SocketOption KeepAlive { get; }
        public static SocketOption DontRoute { get; }
        public static SocketOption Broadcast { get; }
        public static SocketOption Linger { get; }
        public static SocketOption OOBInline { get; }
        public static SocketOption SndBuf { get; }
        public static SocketOption RcvBuf { get; }
        public static SocketOption SndLoWat { get; }
        public static SocketOption RcvLoWat { get; }
        public static SocketOption SndTimeo { get; }
        public static SocketOption RcvTimeo { get; }
        public static SocketOption Error { get; }
        public static SocketOption Type { get; }

        private readonly int _value;
        private SocketOption(int value) => _value = value;

        static unsafe SocketOption()
        {
            nint getDebugSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetDebugSocketOption));
            nint getAcceptConnSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetAcceptConnSocketOption));
            nint getReuseAddrSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetReuseAddrSocketOption));
            nint getKeepAliveSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetKeepAliveSocketOption));
            nint getDontRouteSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetDontRouteSocketOption));
            nint getBroadcastSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetBroadcastSocketOption));
            nint getLingerSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetLingerSocketOption));
            nint getOOBInlineSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetOOBInlineSocketOption));
            nint getSndBufSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetSndBufSocketOption));
            nint getRcvBufSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetRcvBufSocketOption));
            nint getSndLoWatSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetSndLoWatSocketOption));
            nint getRcvLoWatSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetRcvLoWatSocketOption));
            nint getSndTimeoSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetSndTimeoSocketOption));
            nint getRcvTimeoSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetRcvTimeoSocketOption));
            nint getErrorSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetErrorSocketOption));
            nint getTypeSocketOptionPointer = Library.GetExport(nameof(Net), nameof(GetTypeSocketOption));

            GetDebugSocketOption = (delegate* unmanaged[Cdecl]<int>)getDebugSocketOptionPointer;
            GetAcceptConnSocketOption = (delegate* unmanaged[Cdecl]<int>)getAcceptConnSocketOptionPointer;
            GetReuseAddrSocketOption = (delegate* unmanaged[Cdecl]<int>)getReuseAddrSocketOptionPointer;
            GetKeepAliveSocketOption = (delegate* unmanaged[Cdecl]<int>)getKeepAliveSocketOptionPointer;
            GetDontRouteSocketOption = (delegate* unmanaged[Cdecl]<int>)getDontRouteSocketOptionPointer;
            GetBroadcastSocketOption = (delegate* unmanaged[Cdecl]<int>)getBroadcastSocketOptionPointer;
            GetLingerSocketOption = (delegate* unmanaged[Cdecl]<int>)getLingerSocketOptionPointer;
            GetOOBInlineSocketOption = (delegate* unmanaged[Cdecl]<int>)getOOBInlineSocketOptionPointer;
            GetSndBufSocketOption = (delegate* unmanaged[Cdecl]<int>)getSndBufSocketOptionPointer;
            GetRcvBufSocketOption = (delegate* unmanaged[Cdecl]<int>)getRcvBufSocketOptionPointer;
            GetSndLoWatSocketOption = (delegate* unmanaged[Cdecl]<int>)getSndLoWatSocketOptionPointer;
            GetRcvLoWatSocketOption = (delegate* unmanaged[Cdecl]<int>)getRcvLoWatSocketOptionPointer;
            GetSndTimeoSocketOption = (delegate* unmanaged[Cdecl]<int>)getSndTimeoSocketOptionPointer;
            GetRcvTimeoSocketOption = (delegate* unmanaged[Cdecl]<int>)getRcvTimeoSocketOptionPointer;
            GetErrorSocketOption = (delegate* unmanaged[Cdecl]<int>)getErrorSocketOptionPointer;
            GetTypeSocketOption = (delegate* unmanaged[Cdecl]<int>)getTypeSocketOptionPointer;

            Debug = new SocketOption(GetDebugSocketOption());
            AcceptConn = new SocketOption(GetAcceptConnSocketOption());
            ReuseAddr = new SocketOption(GetReuseAddrSocketOption());
            KeepAlive = new SocketOption(GetKeepAliveSocketOption());
            DontRoute = new SocketOption(GetDontRouteSocketOption());
            Broadcast = new SocketOption(GetBroadcastSocketOption());
            Linger = new SocketOption(GetLingerSocketOption());
            OOBInline = new SocketOption(GetOOBInlineSocketOption());
            SndBuf = new SocketOption(GetSndBufSocketOption());
            RcvBuf = new SocketOption(GetRcvBufSocketOption());
            SndLoWat = new SocketOption(GetSndLoWatSocketOption());
            RcvLoWat = new SocketOption(GetRcvLoWatSocketOption());
            SndTimeo = new SocketOption(GetSndTimeoSocketOption());
            RcvTimeo = new SocketOption(GetRcvTimeoSocketOption());
            Error = new SocketOption(GetErrorSocketOption());
            Type = new SocketOption(GetTypeSocketOption());

            Cache = new ConcurrentDictionary<int, SocketOption>();

            Cache.TryAdd(Debug, Debug);
            Cache.TryAdd(AcceptConn, AcceptConn);
            Cache.TryAdd(ReuseAddr, ReuseAddr);
            Cache.TryAdd(KeepAlive, KeepAlive);
            Cache.TryAdd(DontRoute, DontRoute);
            Cache.TryAdd(Broadcast, Broadcast);
            Cache.TryAdd(Linger, Linger);
            Cache.TryAdd(OOBInline, OOBInline);
            Cache.TryAdd(SndBuf, SndBuf);
            Cache.TryAdd(RcvBuf, RcvBuf);
            Cache.TryAdd(SndLoWat, SndLoWat);
            Cache.TryAdd(RcvLoWat, RcvLoWat);
            Cache.TryAdd(SndTimeo, SndTimeo);
            Cache.TryAdd(RcvTimeo, RcvTimeo);
            Cache.TryAdd(Error, Error);
            Cache.TryAdd(Type, Type);
        }

        public override string ToString() => _value.ToString();

        public static implicit operator int(SocketOption option) => option._value;

        public static implicit operator SocketOption(int value)
        {
            if (!Cache.TryGetValue(value, out SocketOption? option))
                throw new InvalidCastException();

            return option;
        }
    }
}
