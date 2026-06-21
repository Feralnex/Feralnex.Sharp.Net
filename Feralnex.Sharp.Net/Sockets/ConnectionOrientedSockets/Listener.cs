using CommunityToolkit.HighPerformance;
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
    public partial class Client : Socket
    {
        public class Listener : Socket
        {
            #region Platform specific information

            private static unsafe delegate* unmanaged[Cdecl]<nint, int, int*, bool> NativeTryListen { get; }
            private static unsafe delegate* unmanaged[Cdecl]<nint, nint, nint, nint, int, int*, bool> NativeTryAccept { get; }
            private static unsafe delegate* unmanaged[Cdecl]<nint, nint, nint, void> NativeBeginAccept { get; }

            #endregion Platform specific information

            protected static IPool<Operation<Client>> AcceptOperationPool { get; }
            protected static IKeyedPool<int, AcceptContext> AcceptPool { get; }

            protected Listener(nint descriptor, Configuration configuration) : base(descriptor, configuration) { }

            static unsafe Listener()
            {
                nint tryListenPointer = Library.GetExport(nameof(Net), nameof(TryListen));
                nint tryAcceptPointer = Library.GetExport(nameof(Net), nameof(TryAccept));
                nint beginAcceptPointer = Library.GetExport(nameof(Net), nameof(BeginAccept));

                NativeTryListen = (delegate* unmanaged[Cdecl]<nint, int, int*, bool>)tryListenPointer;
                NativeTryAccept = (delegate* unmanaged[Cdecl]<nint, nint, nint, nint, int, int*, bool>)tryAcceptPointer;
                NativeBeginAccept = (delegate* unmanaged[Cdecl]<nint, nint, nint, void>)beginAcceptPointer;

                AcceptOperationPool = Pools.GetOrAdd(OnAcceptOperationPoolMissing);
                AcceptPool = KeyedPools.GetOrAdd(TrySelectThreadSafePool, OnAcceptPoolMissing);
            }

            public static bool TryCreate(Configuration configuration, out Listener? listener, out Exception? exception)
            {
                bool success = TryCreate(configuration, out nint descriptor, out exception);

                listener = success
                    ? new Listener(descriptor, configuration)
                    : default;

                return success;
            }

            public unsafe bool TryListen(int pendingQueue, out Exception? exception)
            {
                if (!Bound && !TryBind(out exception))
                    return false;

                int errorCode = default;
                bool success = NativeTryListen(Descriptor, pendingQueue, &errorCode);

                if (success)
                    exception = default;
                else
                    exception = PlatformException.FromCode(errorCode);

                return success;
            }

            public unsafe bool TryAccept(out Client? client, out Exception? exception)
            {
                nint clientDescriptor = (nint)NativeMemory.AllocZeroed(DescriptorSize);
                EndPoint localEndPoint = Configuration.AcquireEndPoint();
                EndPoint remoteEndPoint = Configuration.AcquireEndPoint();
                int endPointSize = localEndPoint.Size;
                int errorCode = default;
                bool success = NativeTryAccept(Descriptor, clientDescriptor, localEndPoint, remoteEndPoint, endPointSize, &errorCode);

                if (success)
                {
                    ReadOnlyEndPoint readOnlyLocalEndPoint = ReadOnlyEndPoint.GetOrAdd(localEndPoint);
                    ReadOnlyEndPoint readOnlyRemoteEndPoint = ReadOnlyEndPoint.GetOrAdd(remoteEndPoint);

                    localEndPoint.Release();
                    remoteEndPoint.Release();

                    client = new Client(clientDescriptor, Configuration, readOnlyLocalEndPoint, readOnlyRemoteEndPoint!);
                    exception = default;
                }
                else
                {
                    client = default;
                    exception = PlatformException.FromCode(errorCode);

                    NativeMemory.Free((void*)clientDescriptor);
                }

                return success;
            }

            public unsafe ValueTask<Client> BeginAccept(AcceptCallback acceptCallback, ErrorCallback errorCallback)
            {
                Operation<Client> operation = AcceptOperationPool.Acquire(OnOperationPoolEmpty<Client>);
                EndPoint localEndPoint = Configuration.AcquireEndPoint();
                EndPoint remoteEndPoint = Configuration.AcquireEndPoint();
                nint remoteDescriptor = (nint)NativeMemory.AllocZeroed(DescriptorSize);
                AcceptContext context = AcceptPool.Acquire(localEndPoint.Size, OnAcceptPoolEmpty);

                operation.Reset();
                context.Hydrate(Descriptor, errorCallback, operation, OnBeginAcceptCompletion, acceptCallback, remoteEndPoint, remoteDescriptor, localEndPoint);

                NativeBeginAccept(IOHandle.Handle, Configuration, context);

                return new ValueTask<Client>(operation);
            }

            private unsafe void OnBeginAcceptCompletion(AcceptContext context)
            {
                Client? client = default;

                if (context.CompletedSuccessfully)
                {
                    int errorCode = default;
                    EndPoint localEndPoint = context.NativeLocalEndPoint;
                    EndPoint remoteEndPoint = context.NativeEndPoint;
                    ReadOnlyEndPoint readOnlyLocalEndPoint = ReadOnlyEndPoint.GetOrAdd(localEndPoint);
                    ReadOnlyEndPoint readOnlyRemoteEndPoint = ReadOnlyEndPoint.GetOrAdd(remoteEndPoint);

                    localEndPoint.Release();
                    remoteEndPoint.Release();

                    client = new Client(context.RemoteSocket, Configuration, readOnlyLocalEndPoint!, readOnlyRemoteEndPoint!);

                    bool success = TryPrepareSocketForAsync(client.Descriptor, IOHandle.Handle, &errorCode);
                    if (success)
                    {
                        context.Operation!.Result = client!;

                        context.ResultCallback?.Invoke(this, client);
                    }
                    else
                    {
                        PlatformException prepareSocketAsyncException = PlatformException.FromCode(errorCode);

                        if (!TryCloseSocket(client.Descriptor, &errorCode))
                        {
                            PlatformException closeException = PlatformException.FromCode(errorCode);

                            Exception exception = new PlatformException(prepareSocketAsyncException.Code | closeException.Code, string.Join(Environment.NewLine, prepareSocketAsyncException.Message, closeException.Message));

                            context.ErrorCallback?.Invoke(this, exception);
                        }
                    }
                }
                else
                {
                    PlatformException exception = PlatformException.FromCode(context.ErrorCode);

                    NativeMemory.Free((void*)context.RemoteSocket);

                    context.ErrorCallback?.Invoke(this, exception);
                }

                context.Operation!.Complete();

                AcceptOperationPool.Release(context.Operation);
            }

            private static bool TrySelectThreadSafePool(ReadOnlySpan<IKeyedPool<int, AcceptContext>> span, out IKeyedPool<int, AcceptContext>? selectedPool)
            {
                selectedPool = default!;

                for (int index = 0; index < span.Length; index++)
                {
                    selectedPool = span.DangerousGetReferenceAt(index);

                    if (selectedPool.IsThreadSafe)
                        return true;
                }

                return false;
            }

            private static ConcurrentPool<Operation<Client>> OnAcceptOperationPoolMissing()
                => new ConcurrentPool<Operation<Client>>();

            private static ConcurrentKeyedPool<int, AcceptContext> OnAcceptPoolMissing()
                => new ConcurrentKeyedPool<int, AcceptContext>();

            protected static AcceptContext OnAcceptPoolEmpty(int endPointSize)
                => new AcceptContext(endPointSize);
        }
    }
}
