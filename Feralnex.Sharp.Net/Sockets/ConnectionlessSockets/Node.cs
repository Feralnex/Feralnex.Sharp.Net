using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Helpers;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Extensions;
using Feralnex.Sharp.Net.Sockets.Contexts;
using Feralnex.Sharp.Threading;
using System;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Net.Sockets
{
    public class Node : Socket
    {
        #region Platform specific information

        private static unsafe delegate* unmanaged[Cdecl]<nint, byte*, uint, int, nint, int, long*, int*, bool> NativeTryReceiveFrom { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, nint, void> NativeBeginReceiveFrom { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, byte*, uint, int, nint, int, long*, int*, bool> NativeTrySendTo { get; }
        private static unsafe delegate* unmanaged[Cdecl]<nint, nint, void> NativeBeginSendTo { get; }

        #endregion Platform specific information

        protected static IPool<NodeContext> TransferPool { get; }

        protected Node(nint descriptor, Configuration configuration) : base(descriptor, configuration) { }

        static unsafe Node()
        {
            nint tryReceiveFromPointer = Library.GetExport(nameof(Net), nameof(TryReceiveFrom));
            nint beginReceiveFromPointer = Library.GetExport(nameof(Net), nameof(BeginReceiveFrom));
            nint trySendToPointer = Library.GetExport(nameof(Net), nameof(TrySendTo));
            nint beginSendToPointer = Library.GetExport(nameof(Net), nameof(BeginSendTo));

            NativeTryReceiveFrom = (delegate* unmanaged[Cdecl]<nint, byte*, uint, int, nint, int, long*, int*, bool>)tryReceiveFromPointer;
            NativeBeginReceiveFrom = (delegate* unmanaged[Cdecl]<nint, nint, void>)beginReceiveFromPointer;
            NativeTrySendTo = (delegate* unmanaged[Cdecl]<nint, byte*, uint, int, nint, int, long*, int*, bool>)trySendToPointer;
            NativeBeginSendTo = (delegate* unmanaged[Cdecl]<nint, nint, void>)beginSendToPointer;

            TransferPool = Pools.GetOrAdd(TrySelectThreadSafePool, OnPoolMissing<NodeContext>);
        }

        public static bool TryCreate(Configuration configuration, out Node? node, out Exception? exception)
        {
            bool success = TryCreate(configuration, out nint descriptor, out exception);

            node = success
                ? new Node(descriptor, configuration)
                : default;

            return success;
        }

        public unsafe bool TryReceiveFrom(ref byte buffer, int flags, out ReadOnlyEndPoint? remoteEndPoint, out Exception? exception)
        {
            EndPoint endPoint = Configuration.AcquireEndPoint();
            byte data = default;
            long bytesReceived = default;
            int endPointSize = endPoint.Size;
            int errorCode = default;
            bool success = NativeTryReceiveFrom(Descriptor, &data, 1, flags, endPoint, endPointSize, &bytesReceived, &errorCode);

            if (success)
            {
                remoteEndPoint = ReadOnlyEndPoint.GetOrAdd(endPoint);

                endPoint.Release();

                buffer = data;
                exception = default;
            }
            else
            {
                remoteEndPoint = default;
                exception = PlatformException.FromCode(errorCode);
            }

            return success;
        }

        public unsafe bool TryReceiveFrom(byte[] buffer, int length, int flags, out ReadOnlyEndPoint? remoteEndPoint, out int bytesReceived, out Exception? exception)
        {
            bytesReceived = default;

            if (buffer is null)
            {
                remoteEndPoint = default;
                exception = new ArgumentNullException(nameof(buffer));

                return false;
            }

            EndPoint endPoint = Configuration.AcquireEndPoint();
            nint nativeBuffer = AcquireNativeBuffer(length);
            int endPointSize = endPoint.Size;
            long bytesCount = default;
            int errorCode = default;
            bool success = NativeTryReceiveFrom(Descriptor, (byte*)nativeBuffer, (uint)length, flags, endPoint, endPointSize, &bytesCount, &errorCode);

            if (success)
            {
                remoteEndPoint = ReadOnlyEndPoint.GetOrAdd(endPoint);

                Marshal.Copy(nativeBuffer, buffer, 0, length);
                endPoint.Release();

                bytesReceived = (int)bytesCount;
                exception = default;
            }
            else
            {
                remoteEndPoint = default;
                exception = PlatformException.FromCode(errorCode);
            }

            ReleaseNativeBuffer(nativeBuffer);

            return success;
        }

        public unsafe ValueTask<int> BeginReceiveFrom(byte[] buffer, int length, int flags, TransferCallback? transferCallback, ErrorCallback? errorCallback)
        {
            if (!Bound && !TryBind(out Exception? exception))
            {
                errorCallback?.Invoke(this, exception!);

                return new ValueTask<int>(-1);
            }

            Operation<int> operation = TransferOperationPool.Acquire(OnOperationPoolEmpty<int>);
            NodeContext context = TransferPool.Acquire(OnPoolEmpty<NodeContext>);
            NativeList<byte> nativeBuffer = AcquireNativeBuffer(length);
            EndPoint endPoint = Configuration.AcquireEndPoint();

            operation.Reset();
            context!.Hydrate(Descriptor, errorCallback, operation, OnBeginReceiveFromCompletion, transferCallback, buffer, length, nativeBuffer, flags, endPoint);

            NativeBeginReceiveFrom(IOHandle.Handle, context);

            return new ValueTask<int>(operation);
        }

        public unsafe bool TrySendTo(byte buffer, int flags, EndPoint remoteEndPoint, out Exception? exception)
        {
            if (remoteEndPoint is null)
            {
                exception = new ArgumentNullException(nameof(remoteEndPoint));

                return false;
            }

            if (!Bound && !TryBind(out exception))
                return false;

            long bytesCount = default;
            int errorCode = default;
            bool success = NativeTrySendTo(Descriptor, &buffer, 1, flags, remoteEndPoint, remoteEndPoint.Size, &bytesCount, &errorCode);

            if (success)
                exception = default;
            else
                exception = PlatformException.FromCode(errorCode);

            return success;
        }

        public unsafe bool TrySendTo(byte[] buffer, int length, int flags, EndPoint remoteEndPoint, out int bytesSent, out Exception? exception)
        {
            bytesSent = default;

            if (buffer is null)
            {
                exception = new ArgumentNullException(nameof(buffer));

                return false;
            }
            if (remoteEndPoint is null)
            {
                exception = new ArgumentNullException(nameof(remoteEndPoint));

                return false;
            }

            if (!Bound && !TryBind(out exception))
                return false;

            nint nativeBuffer = AcquireNativeBuffer(length);
            Marshal.Copy(buffer, 0, nativeBuffer, length);
            long bytesCount = default;
            int errorCode = default;
            bool success = NativeTrySendTo(Descriptor, (byte*)nativeBuffer, (uint)length, flags, remoteEndPoint, remoteEndPoint.Size, &bytesCount, &errorCode);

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

        public unsafe ValueTask<int> BeginSendTo(byte[] buffer, int length, int flags, ReadOnlyEndPoint remoteEndPoint, TransferCallback? transferCallback, ErrorCallback? errorCallback)
        {
            if (!Bound && !TryBind(out Exception? exception))
            {
                errorCallback?.Invoke(this, exception!);

                return new ValueTask<int>(-1);
            }

            Operation<int> operation = TransferOperationPool.Acquire(OnOperationPoolEmpty<int>);
            NodeContext context = TransferPool.Acquire(OnPoolEmpty<NodeContext>);
            NativeList<byte> nativeBuffer = AcquireNativeBuffer(length);

            Marshal.Copy(buffer, 0, nativeBuffer, length);

            operation.Reset();
            context!.Hydrate(Descriptor, errorCallback, operation, OnBeginSendToCompletion, transferCallback, buffer, length, nativeBuffer, flags, remoteEndPoint);

            NativeBeginSendTo(IOHandle.Handle, context);

            if (context.CompletedSynchronously)
            {
                OnBeginSendToCompletion(context);

                return new ValueTask<int>((int)context.BytesTransferred);
            }

            return new ValueTask<int>(operation);
        }

        private void OnBeginReceiveFromCompletion(NodeContext context)
        {
            if (context.CompletedSuccessfully)
            {
                EndPoint endPoint = context.NativeEndPoint;
                ReadOnlyEndPoint readOnlyEndPoint = ReadOnlyEndPoint.GetOrAdd(endPoint);

                endPoint.Release();

                Marshal.Copy(context.NativeBuffer, context.Buffer!, 0, (int)context.BytesTransferred);

                context.Operation!.Result = (int)context.BytesTransferred;

                context.ResultCallback?.Invoke(this, readOnlyEndPoint!, context.Buffer!, (int)context.BytesTransferred);
            }
            else
            {
                OnFailedTransferCompletion(context);
            }

            OnAfterTransferCompletion(context);
        }

        private void OnBeginSendToCompletion(NodeContext context)
        {
            if (context.CompletedSuccessfully)
            {
                ReadOnlyEndPoint endPoint = context.NativeEndPoint;

                context.Operation!.Result = (int)context.BytesTransferred;

                context.ResultCallback?.Invoke(this, endPoint!, context.Buffer!, (int)context.BytesTransferred);
            }
            else
            {
                OnFailedTransferCompletion(context);
            }

            OnAfterTransferCompletion(context);
        }

        private void OnFailedTransferCompletion(NodeContext context)
        {
            PlatformException exception = PlatformException.FromCode(context.ErrorCode);

            context.Operation!.Result = -1;

            context.ErrorCallback?.Invoke(this, exception);
        }

        private void OnAfterTransferCompletion(NodeContext context)
        {
            context.Operation!.Complete();

            ReleaseNativeBuffer(context.NativeBuffer);
            TransferOperationPool.Release(context.Operation);
        }
    }
}
