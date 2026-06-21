using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Helpers;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Exceptions;
using Feralnex.Sharp.Net.Extensions;
using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Net.Sockets
{
    public partial class Client : Socket
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<nint, nint, int, int*, bool> NativeTryConnect { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, nint, nint, void> NativeBeginConnect { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, int*, bool> NativeTryShutdown { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, nint, nint, void> NativeBeginShutdown { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, byte*, uint, int, long*, int*, bool> NativeTryReceive { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, nint, void> NativeBeginReceive { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, byte*, uint, int, long*, int*, bool> NativeTrySend { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, nint, void> NativeBeginSend { get; }

        #endregion Platform specific information

        protected static NotConnectedException NotConnectedException { get; }
        protected static IPool<ConnectContext> ConnectPool { get; }
        protected static IPool<ShutdownContext> ShutdownPool { get; }
        protected static IPool<ClientContext> TransferPool { get; }
        protected static IPool<Operation<bool>> ConnectionOperationPool { get; }

        public bool Connected => RemoteEndPoint.HasSome;

        protected Reference<ReadOnlyEndPoint> RemoteEndPoint { get; }

        protected Client(nint descriptor, Configuration configuration) : base(descriptor, configuration)
        {
            RemoteEndPoint = new Reference<ReadOnlyEndPoint>();
        }

        protected Client(nint descriptor, Configuration configuration, ReadOnlyEndPoint localEndPoint) : base(descriptor, configuration, localEndPoint)
        {
            RemoteEndPoint = new Reference<ReadOnlyEndPoint>();
        }

        protected Client(nint descriptor, Configuration configuration, ReadOnlyEndPoint localEndPoint, ReadOnlyEndPoint remoteEndPoint) : this(descriptor, configuration, localEndPoint)
        {
            RemoteEndPoint.Set(remoteEndPoint);
        }

        static unsafe Client()
        {
            nint tryConnectPointer = Library.GetExport(nameof(Net), nameof(TryConnect));
            nint beginConnectPointer = Library.GetExport(nameof(Net), nameof(BeginConnect));
            nint tryShutdownPointer = Library.GetExport(nameof(Net), nameof(TryShutdown));
            nint beginShutdownPointer = Library.GetExport(nameof(Net), nameof(BeginShutdown));
            nint tryReceivePointer = Library.GetExport(nameof(Net), nameof(TryReceive));
            nint beginReceivePointer = Library.GetExport(nameof(Net), nameof(BeginReceive));
            nint trySendPointer = Library.GetExport(nameof(Net), nameof(TrySend));
            nint beginSendPointer = Library.GetExport(nameof(Net), nameof(BeginSend));

            NativeTryConnect = (delegate* unmanaged[Cdecl]<nint, nint, int, int*, bool>)tryConnectPointer;
            NativeBeginConnect = (delegate* unmanaged[Cdecl]<nint, nint, nint, void>)beginConnectPointer;
            NativeTryShutdown = (delegate* unmanaged[Cdecl]<nint, int*, bool>)tryShutdownPointer;
            NativeBeginShutdown = (delegate* unmanaged[Cdecl]<nint, nint, nint, void>)beginShutdownPointer;
            NativeTryReceive = (delegate* unmanaged[Cdecl]<nint, byte*, uint, int, long*, int*, bool>)tryReceivePointer;
            NativeBeginReceive = (delegate* unmanaged[Cdecl]<nint, nint, void>)beginReceivePointer;
            NativeTrySend = (delegate* unmanaged[Cdecl]<nint, byte*, uint, int, long*, int*, bool>)trySendPointer;
            NativeBeginSend = (delegate* unmanaged[Cdecl]<nint, nint, void>)beginSendPointer;

            NotConnectedException = new NotConnectedException(SocketError.NotConnected);
            ConnectPool = Pools.GetOrAdd(TrySelectThreadSafePool, OnPoolMissing<ConnectContext>);
            ShutdownPool = Pools.GetOrAdd(TrySelectThreadSafePool, OnPoolMissing<ShutdownContext>);
            TransferPool = Pools.GetOrAdd(TrySelectThreadSafePool, OnPoolMissing<ClientContext>);
            ConnectionOperationPool = Pools.GetOrAdd(OnConnectionOperationPoolMissing);
        }

        public static bool TryCreate(Configuration configuration, out Client? client, out Exception? exception)
        {
            bool success = TryCreate(configuration, out nint descriptor, out exception);

            client = success
                ? new Client(descriptor, configuration)
                : default;

            return success;
        }

        public bool TryGetRemoteEndPoint(out ReadOnlyEndPoint? endPoint)
            => RemoteEndPoint.TryGet(out endPoint);

        public unsafe bool TryConnect(ReadOnlyEndPoint endPoint, out Exception? exception)
        {
            if (endPoint is null)
            {
                exception = new ArgumentNullException(nameof(endPoint));

                return false;
            }

            if (!Bound && !TryBind(out exception))
                return false;

            int errorCode = default;
            bool success = NativeTryConnect(Descriptor, endPoint, endPoint.Size, &errorCode);

            if (success)
            {
                RemoteEndPoint.Set(endPoint);

                exception = default;
            }
            else
            {
                exception = PlatformException.FromCode(errorCode);
            }

            return success;
        }

        public unsafe ValueTask<bool> BeginConnect(ReadOnlyEndPoint endPoint, ConnectCallback connectedCallback, ErrorCallback errorCallback)
        {
            if (!Bound && !TryBind(out Exception? exception))
            {
                errorCallback?.Invoke(this, exception!);

                return new ValueTask<bool>(false);
            }

            Operation<bool> operation = ConnectionOperationPool.Acquire(OnOperationPoolEmpty<bool>);
            ConnectContext context = ConnectPool.Acquire(OnPoolEmpty<ConnectContext>);

            operation.Reset();
            context!.Hydrate(Descriptor, errorCallback, operation, OnBeginConnectCompletion, connectedCallback, endPoint);

            NativeBeginConnect(IOHandle.Handle, Configuration, context);

            return new ValueTask<bool>(operation);
        }

        public unsafe bool TryShutdown(out Exception? exception)
        {
            if (RemoteEndPoint.IfNone(OnNoneRemoteEndPoint, out exception))
                return false;

            int errorCode = default;
            bool success = NativeTryShutdown(Descriptor, &errorCode);

            if (success)
            {
                RemoteEndPoint.Clear();

                exception = default;
            }
            else
            {
                exception = PlatformException.FromCode(errorCode);
            }

            return success;
        }

        public unsafe ValueTask<bool> BeginShutdown(ShutdownCallback shutdownCallback, ErrorCallback errorCallback)
        {
            if (RemoteEndPoint.IfNone(OnNoneRemoteEndPoint, errorCallback))
                return new ValueTask<bool>(false);

            Operation<bool> operation = ConnectionOperationPool.Acquire(OnOperationPoolEmpty<bool>);
            operation.Reset();
            ShutdownContext context = ShutdownPool.Acquire(OnPoolEmpty<ShutdownContext>);

            context.Hydrate(Descriptor, errorCallback, operation, OnBeginShutdownCompletion, shutdownCallback);

            NativeBeginShutdown(IOHandle.Handle, Configuration, context);

            if (context.CompletedSynchronously)
            {
                OnBeginShutdownCompletion(context);

                return new ValueTask<bool>(context.CompletedSuccessfully);
            }

            return new ValueTask<bool>(operation);
        }

        public unsafe bool TryReceive(ref byte buffer, int flags, out Exception? exception)
        {
            if (RemoteEndPoint.IfNone(OnNoneRemoteEndPoint, out exception))
                return false;

            byte data = default;
            long bytesCount = default;
            int errorCode = default;
            bool success = NativeTryReceive(Descriptor, &data, 1, flags, &bytesCount, &errorCode);

            if (success)
            {
                buffer = data;
                exception = default;
            }
            else
            {
                exception = PlatformException.FromCode(errorCode);
            }

            return success;
        }

        public unsafe bool TryReceive(byte[] buffer, int length, int flags, out int bytesReceived, out Exception? exception)
        {
            bytesReceived = default;

            if (RemoteEndPoint.IfNone(OnNoneRemoteEndPoint, out exception))
                return false;

            if (buffer is null)
            {
                exception = new ArgumentNullException(nameof(buffer));

                return false;
            }

            nint nativeBuffer = AcquireNativeBuffer(length);
            long bytesCount = default;
            int errorCode = default;
            bool success = NativeTryReceive(Descriptor, (byte*)nativeBuffer, (uint)length, flags, &bytesCount, &errorCode);

            if (success)
            {
                Marshal.Copy(nativeBuffer, buffer, 0, length);
                bytesReceived = (int)bytesCount;
                exception = default;
            }
            else
            {
                exception = PlatformException.FromCode(errorCode);
            }

            ReleaseNativeBuffer(nativeBuffer);

            return success;
        }

        public unsafe ValueTask<int> BeginReceive(byte[] buffer, int length, int flags, TransferCallback? transferCallback, ErrorCallback? errorCallback)
        {
            if (!TryGetRemoteEndPoint(out ReadOnlyEndPoint? remoteEndPoint))
            {
                OnNoneRemoteEndPoint(errorCallback);

                return new ValueTask<int>(-1);
            }

            Operation<int> operation = TransferOperationPool.Acquire(OnOperationPoolEmpty<int>);
            ClientContext context = TransferPool.Acquire(OnPoolEmpty<ClientContext>);
            NativeList<byte> nativeBuffer = AcquireNativeBuffer(length);

            operation.Reset();
            context!.Hydrate(Descriptor, errorCallback, operation, OnBeginReceiveCompletion, transferCallback, buffer, length, nativeBuffer, flags, remoteEndPoint!);

            NativeBeginReceive(IOHandle.Handle, context);

            return new ValueTask<int>(operation);
        }

        public unsafe bool TrySend(byte buffer, int flags, out Exception? exception)
        {
            if (RemoteEndPoint.IfNone(OnNoneRemoteEndPoint, out exception))
                return false;

            long bytesCount = default;
            int errorCode = default;
            bool success = NativeTrySend(Descriptor, &buffer, 1, flags, &bytesCount, &errorCode);

            if (success)
                exception = default;
            else
                exception = PlatformException.FromCode(errorCode);

            return success;
        }

        public unsafe bool TrySend(byte[] buffer, int length, int flags, out int bytesSent, out Exception? exception)
        {
            bytesSent = default;

            if (RemoteEndPoint.IfNone(OnNoneRemoteEndPoint, out exception))
                return false;

            if (buffer is null)
            {
                exception = new ArgumentNullException(nameof(buffer));

                return false;
            }

            nint nativeBuffer = AcquireNativeBuffer(length);

            Marshal.Copy(buffer, 0, nativeBuffer, length);

            long bytesCount = default;
            int errorCode = default;
            bool success = NativeTrySend(Descriptor, (byte*)nativeBuffer, (uint)length, flags, &bytesCount, &errorCode);

            if (success)
            {
                bytesSent = (int)bytesCount;
                exception = default;
            }
            else
            {
                exception = PlatformException.FromCode(errorCode);
            }

            ReleaseNativeBuffer(nativeBuffer);

            return success;
        }

        public unsafe ValueTask<int> BeginSend(byte[] buffer, int length, int flags, TransferCallback? transferCallback, ErrorCallback? errorCallback)
        {
            if (!TryGetRemoteEndPoint(out ReadOnlyEndPoint? remoteEndPoint))
            {
                OnNoneRemoteEndPoint(errorCallback);

                return new ValueTask<int>(-1);
            }

            Operation<int> operation = TransferOperationPool.Acquire(OnOperationPoolEmpty<int>);
            ClientContext context = TransferPool.Acquire(OnPoolEmpty<ClientContext>);
            NativeList<byte> nativeBuffer = AcquireNativeBuffer(length);

            Marshal.Copy(buffer, 0, nativeBuffer, length);

            operation.Reset();
            context!.Hydrate(Descriptor, errorCallback, operation, OnBeginSendCompletion, transferCallback, buffer, length, nativeBuffer, flags, remoteEndPoint!);

            NativeBeginSend(IOHandle.Handle, context);

            if (context.CompletedSynchronously)
            {
                OnBeginSendCompletion(context);

                return new ValueTask<int>((int)context.BytesTransferred);
            }

            return new ValueTask<int>(operation);
        }

        protected override void OnClosed()
        {
            base.OnClosed();

            RemoteEndPoint.Clear();
        }

        private void OnBeginConnectCompletion(ConnectContext context)
        {
            if (context.CompletedSuccessfully)
            {
                RemoteEndPoint.Set(context.NativeEndPoint);

                context.ResultCallback?.Invoke(this, context.NativeEndPoint);
            }
            else
            {
                ConnectionException exception = new ConnectionException(PlatformException.FromCode(context.ErrorCode), context.NativeEndPoint);

                context.ErrorCallback?.Invoke(this, exception);
            }

            context.Operation!.Result = context.CompletedSuccessfully;
            context.Operation.Complete();

            ConnectionOperationPool.Release(context.Operation);
        }

        private void OnBeginShutdownCompletion(ShutdownContext context)
        {
            if (context.CompletedSuccessfully)
            {
                RemoteEndPoint.Clear();

                context.ResultCallback?.Invoke(this);
            }
            else
            {
                PlatformException exception = PlatformException.FromCode(context.ErrorCode);

                context.ErrorCallback?.Invoke(this, exception);
            }

            context.Operation!.Result = context.CompletedSuccessfully;
            context.Operation.Complete();

            ConnectionOperationPool.Release(context.Operation);
        }

        private void OnBeginReceiveCompletion(ClientContext context)
        {
            int bytesTransferred = (int)context.BytesTransferred;

            if (context.CompletedSuccessfully)
            {
                Marshal.Copy(context.NativeBuffer, context.Buffer!, 0, bytesTransferred);

                context.Operation!.Result = bytesTransferred;

                context.ResultCallback?.Invoke(this, context.EndPoint!, context.Buffer!, bytesTransferred);
            }
            else
            {
                OnFailedTransferCompletion(context);
            }

            OnAfterTransferCompletion(context);
        }

        private void OnBeginSendCompletion(ClientContext context)
        {
            int bytesTransferred = (int)context.BytesTransferred;

            if (context.CompletedSuccessfully)
            {
                context.Operation!.Result = bytesTransferred;

                context.ResultCallback?.Invoke(this, context.EndPoint!, context.Buffer!, bytesTransferred);
            }
            else
            {
                OnFailedTransferCompletion(context);
            }

            OnAfterTransferCompletion(context);
        }

        private void OnFailedTransferCompletion(ClientContext context)
        {
            PlatformException exception = PlatformException.FromCode(context.ErrorCode);

            context.Operation!.Result = -1;

            context.ErrorCallback?.Invoke(this, exception);
        }

        private void OnAfterTransferCompletion(ClientContext context)
        {
            context.Operation!.Complete();

            ReleaseNativeBuffer(context.NativeBuffer);
            TransferOperationPool.Release(context.Operation);
        }

        private NotConnectedException OnNoneRemoteEndPoint()
            => NotConnectedException;

        private void OnNoneRemoteEndPoint(ErrorCallback? errorCallback)
        {
            NotConnectedException notConnectedException = OnNoneRemoteEndPoint();

            errorCallback?.Invoke(this, notConnectedException);
        }

        private static ConcurrentPool<Operation<bool>> OnConnectionOperationPoolMissing()
            => new ConcurrentPool<Operation<bool>>();
    }
}
