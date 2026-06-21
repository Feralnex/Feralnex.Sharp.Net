using Feralnex.Sharp.Helpers;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class IPv4EndPoint : IPEndPoint
    {
        public static new class Platform
        {
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv4EndPointMinimumSize { get; }
            public static unsafe delegate* unmanaged[Cdecl]<sbyte*, byte*, int*, int*, bool> TryParseIPv4Address { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv4EndPointAddressFamilyOffset { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv4EndPointPortOffset { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetIPv4EndPointAddressOffset { get; }

            public static int MinimumSize { get; }
            public static int AddressFamilyOffset { get; }
            public static int PortOffset { get; }
            public static int AddressOffset { get; }
            public static int ContentAccessPosition { get; }

            static unsafe Platform()
            {
                nint getIPv4EndPointMinimumSizePointer = Library.GetExport(nameof(Net), nameof(GetIPv4EndPointMinimumSize));
                nint tryParseIPv4AddressPointer = Library.GetExport(nameof(Net), nameof(TryParseIPv4Address));
                nint getIPv4EndPointAddressFamilyOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv4EndPointAddressFamilyOffset));
                nint getIPv4EndPointPortOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv4EndPointPortOffset));
                nint getIPv4EndPointAddressOffsetPointer = Library.GetExport(nameof(Net), nameof(GetIPv4EndPointAddressOffset));

                GetIPv4EndPointMinimumSize = (delegate* unmanaged[Cdecl]<int>)getIPv4EndPointMinimumSizePointer;
                TryParseIPv4Address = (delegate* unmanaged[Cdecl]<sbyte*, byte*, int*, int*, bool>)tryParseIPv4AddressPointer;
                GetIPv4EndPointAddressFamilyOffset = (delegate* unmanaged[Cdecl]<int>)getIPv4EndPointAddressFamilyOffsetPointer;
                GetIPv4EndPointPortOffset = (delegate* unmanaged[Cdecl]<int>)getIPv4EndPointPortOffsetPointer;
                GetIPv4EndPointAddressOffset = (delegate* unmanaged[Cdecl]<int>)getIPv4EndPointAddressOffsetPointer;

                MinimumSize = GetIPv4EndPointMinimumSize();
                AddressFamilyOffset = GetIPv4EndPointAddressFamilyOffset();
                PortOffset = GetIPv4EndPointPortOffset();
                AddressOffset = GetIPv4EndPointAddressOffset();
                ContentAccessPosition = AddressOffset + sizeof(uint);
            }
        }
    }
}