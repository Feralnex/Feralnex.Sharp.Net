using Feralnex.Sharp.Helpers;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class EndPoint
    {
        public static class Platform
        {
            public static unsafe delegate* unmanaged[Cdecl]<int> GetEndPointMinimumSize { get; }
            public static unsafe delegate* unmanaged[Cdecl]<int> GetEndPointAddressFamilyOffset { get; }

            public static int MinimumSize { get; }
            public static int AddressFamilyOffset { get; }
            public static int ContentAccessPosition { get; }

            static unsafe Platform()
            {
                nint getEndPointMinimumSizePointer = Library.GetExport(nameof(Net), nameof(GetEndPointMinimumSize));
                nint getEndPointAddressFamilyOffsetPointer = Library.GetExport(nameof(Net), nameof(GetEndPointAddressFamilyOffset));

                GetEndPointMinimumSize = (delegate* unmanaged[Cdecl]<int>)getEndPointMinimumSizePointer;
                GetEndPointAddressFamilyOffset = (delegate* unmanaged[Cdecl]<int>)getEndPointAddressFamilyOffsetPointer;

                MinimumSize = GetEndPointMinimumSize();
                AddressFamilyOffset = GetEndPointAddressFamilyOffset();
                ContentAccessPosition = AddressFamilyOffset + sizeof(ushort);
            }
        }
    }
}