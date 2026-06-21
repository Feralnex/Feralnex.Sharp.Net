using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Helpers;
using Feralnex.Sharp.Net.EndPoints;

namespace Feralnex.Sharp.Net.Sockets.Contexts
{
    public class AcceptContext : ConnectContext<Client, AcceptContext, AcceptCallback>
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<int, nint> NewAcceptContext { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, void> DeleteAcceptContext { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetAcceptContextRemoteSocketOffset { get; }
        private static unsafe delegate* unmanaged[Cdecl]<int> GetAcceptContextLocalEndPointOffset { get; }

        protected unsafe override delegate* unmanaged[Cdecl]<nint, void> Destructor => DeleteAcceptContext;

        private static readonly int _remoteSocketOffset;
        private static readonly int _localEndPointOffset;

        #endregion Platform specific information

        protected static IKeyedPool<int, AcceptContext> Pool { get; private set; }

        // Hold the reference so it won't be cleared from EndPoint reverse cache
        protected EndPoint? _localEndPoint;

        public unsafe nint RemoteSocket
        {
            get => Pointer.DangerousToNInt(Content, _remoteSocketOffset);
            set => Pointer.DangerousInsert(Content, _remoteSocketOffset, value);
        }
        public EndPoint? LocalEndPoint
        {
            get => _localEndPoint;
            set
            {
                _localEndPoint = value;

                if (value is not null)
                    NativeLocalEndPoint = value;
            }
        }
        public unsafe nint NativeLocalEndPoint
        {
            get => Pointer.DangerousToNInt(Content, _localEndPointOffset);
            set => Pointer.DangerousInsert(Content, _localEndPointOffset, value);
        }

        public unsafe AcceptContext(int endPointSize) : base(NewAcceptContext(endPointSize)) { }

        static unsafe AcceptContext()
        {
            nint newAcceptContextPointer = Library.GetExport(nameof(Net), nameof(NewAcceptContext));
            nint deleteAcceptContextPointer = Library.GetExport(nameof(Net), nameof(DeleteAcceptContext));
            nint getAcceptContextRemoteSocketOffsetPointer = Library.GetExport(nameof(Net), nameof(GetAcceptContextRemoteSocketOffset));
            nint getAcceptContextLocalEndPointOffsetPointer = Library.GetExport(nameof(Net), nameof(GetAcceptContextLocalEndPointOffset));

            NewAcceptContext = (delegate* unmanaged[Cdecl]<int, nint>)newAcceptContextPointer;
            DeleteAcceptContext = (delegate* unmanaged[Cdecl]<nint, void>)deleteAcceptContextPointer;
            GetAcceptContextRemoteSocketOffset = (delegate* unmanaged[Cdecl]<int>)getAcceptContextRemoteSocketOffsetPointer;
            GetAcceptContextLocalEndPointOffset = (delegate* unmanaged[Cdecl]<int>)getAcceptContextLocalEndPointOffsetPointer;

            _remoteSocketOffset = GetAcceptContextRemoteSocketOffset();
            _localEndPointOffset = GetAcceptContextLocalEndPointOffset();

            Pool = KeyedPools.GetOrAdd(TrySelectThreadSafePool, OnPoolMissing<int>);
        }

        protected override void OnCompleted()
            => CompletionCallback!(this);

        protected override void Release()
        {
            _endPoint = null;
            _localEndPoint = null;

            Pool.Release((int)EndPointLength, this);
        }
    }
}
