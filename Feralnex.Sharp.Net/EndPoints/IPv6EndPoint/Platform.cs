using Feralnex.Sharp.Helpers;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class IPv6EndPoint : IPEndPoint
    {
        public static new class Platform
        {
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv6EndPointMinimumSize { get; }
            public static unsafe delegate* unmanaged[Cdecl]<sbyte*, byte*, int*, int*, bool> TryParseIPv6Address { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv6EndPointAddressFamilyOffset { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv6EndPointPortOffset { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv6EndPointFlowInformationOffset { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv6EndPointAddressOffset { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv6EndPointScopeIdOffset { get; }

            public static int MinimumSize { get; }
            public static int AddressFamilyOffset { get; }
            public static int PortOffset { get; }
            public static int FlowInformationOffset { get; }
            public static int AddressOffset { get; }
            public static int ScopeIdOffset { get; }
            public static int ContentAccessPosition { get; }

            static unsafe Platform()
            {
                nint getIPv6EndPointMinimumSizePointer = Library.GetExport(nameof(Net), nameof(GetIPv6EndPointMinimumSize));
                nint tryParseIPv6AddressPointer = Library.GetExport(nameof(Net), nameof(TryParseIPv6Address));
                nint getIPv6EndPointAddressFamilyOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv6EndPointAddressFamilyOffset));
                nint getIPv6EndPointPortOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv6EndPointPortOffset));
                nint getIPv6EndPointFlowInformationOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv6EndPointFlowInformationOffset));
                nint getIPv6EndPointAddressOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv6EndPointAddressOffset));
                nint getIPv6EndPointScopeIdOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv6EndPointScopeIdOffset));

                GetIPv6EndPointMinimumSize = (delegate* unmanaged[Cdecl]<int>)getIPv6EndPointMinimumSizePointer;
                TryParseIPv6Address = (delegate* unmanaged[Cdecl]<sbyte*, byte*, int*, int*, bool>)tryParseIPv6AddressPointer;
                GetIPv6EndPointAddressFamilyOffset = (delegate* unmanaged[Cdecl]<int>)getIPv6EndPointAddressFamilyOffsetPointer;
                GetIPv6EndPointPortOffset = (delegate* unmanaged[Cdecl]<int>)getIPv6EndPointPortOffsetPointer;
                GetIPv6EndPointFlowInformationOffset = (delegate* unmanaged[Cdecl]<int>)getIPv6EndPointFlowInformationOffsetPointer;
                GetIPv6EndPointAddressOffset = (delegate* unmanaged[Cdecl]<int>)getIPv6EndPointAddressOffsetPointer;
                GetIPv6EndPointScopeIdOffset = (delegate* unmanaged[Cdecl]<int>)getIPv6EndPointScopeIdOffsetPointer;

                MinimumSize = GetIPv6EndPointMinimumSize();
                AddressFamilyOffset = GetIPv6EndPointAddressFamilyOffset();
                PortOffset = GetIPv6EndPointPortOffset();
                FlowInformationOffset = GetIPv6EndPointFlowInformationOffset();
                AddressOffset = GetIPv6EndPointAddressOffset();
                ScopeIdOffset = GetIPv6EndPointScopeIdOffset();
                ContentAccessPosition = ScopeIdOffset + sizeof(ushort);
            }
        }
    }
}