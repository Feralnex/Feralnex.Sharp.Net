using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Extensions;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Sockets;
using System;

namespace Feralnex.Sharp.Net.Communication.Protocols
{
    public abstract class Protocol<TProtocol>
        where TProtocol : Protocol<TProtocol>
    {
        public event BoundHandler<TProtocol> Bound
        {
            add => BoundListeners.Add(value);
            remove => BoundListeners.Remove(value);
        }
        public event FailedToBindHandler<TProtocol> FailedToBind
        {
            add => FailedToBindListeners.Add(value);
            remove => FailedToBindListeners.Remove(value);
        }
        public event PacketReceivedHandler<TProtocol> PacketReceived
        {
            add => PacketReceivedListeners.Add(value);
            remove => PacketReceivedListeners.Remove(value);
        }
        public event FailedToReceiveHandler<TProtocol> FailedToReceive
        {
            add => FailedToReceiveListeners.Add(value);
            remove => FailedToReceiveListeners.Remove(value);
        }
        public event FailedToSendHandler<TProtocol> FailedToSend
        {
            add => FailedToSendListeners.Add(value);
            remove => FailedToSendListeners.Remove(value);
        }
        public event ClosedHandler<TProtocol> Closed
        {
            add => ClosedListeners.Add(value);
            remove => ClosedListeners.Remove(value);
        }
        public event FailedToCloseHandler<TProtocol> FailedToClose
        {
            add => FailedToCloseListeners.Add(value);
            remove => FailedToCloseListeners.Remove(value);
        }

        protected static IKeyedPool<int, Packet> PacketPool { get; }

        protected abstract Socket Socket { get; }

        protected References<BoundHandler<TProtocol>> BoundListeners { get; set; }
        protected References<FailedToBindHandler<TProtocol>> FailedToBindListeners { get; set; }
        protected References<PacketReceivedHandler<TProtocol>> PacketReceivedListeners { get; set; }
        protected References<FailedToReceiveHandler<TProtocol>> FailedToReceiveListeners { get; set; }
        protected References<FailedToSendHandler<TProtocol>> FailedToSendListeners { get; set; }
        protected References<ClosedHandler<TProtocol>> ClosedListeners { get; set; }
        protected References<FailedToCloseHandler<TProtocol>> FailedToCloseListeners { get; set; }

        protected bool InBigEndian { get; private set; }

        public Protocol(bool inBigEndian)
        {
            BoundListeners = new References<BoundHandler<TProtocol>>();
            FailedToBindListeners = new References<FailedToBindHandler<TProtocol>>();
            PacketReceivedListeners = new References<PacketReceivedHandler<TProtocol>>();
            FailedToReceiveListeners = new References<FailedToReceiveHandler<TProtocol>>();
            FailedToSendListeners = new References<FailedToSendHandler<TProtocol>>();
            ClosedListeners = new References<ClosedHandler<TProtocol>>();
            FailedToCloseListeners = new References<FailedToCloseHandler<TProtocol>>();

            InBigEndian = inBigEndian;
        }

        protected Protocol(bool inBigEndian,
            References<PacketReceivedHandler<TProtocol>> packetReceivedListeners,
            References<FailedToReceiveHandler<TProtocol>> failedToReceiveListeners,
            References<FailedToSendHandler<TProtocol>> failedToSendListeners)
        {
            BoundListeners = new References<BoundHandler<TProtocol>>();
            FailedToBindListeners = new References<FailedToBindHandler<TProtocol>>();
            PacketReceivedListeners = packetReceivedListeners;
            FailedToReceiveListeners = failedToReceiveListeners;
            FailedToSendListeners = failedToSendListeners;
            ClosedListeners = new References<ClosedHandler<TProtocol>>();
            FailedToCloseListeners = new References<FailedToCloseHandler<TProtocol>>();

            InBigEndian = inBigEndian;
        }

        static Protocol()
        {
            PacketPool = KeyedPools.GetOrAdd(OnPacketPoolMissing);
        }

        public bool TryGetLocalEndPoint(out ReadOnlyEndPoint? endPoint)
            => Socket.TryGetLocalEndPoint(out endPoint);

        public bool TryBind(EndPoint endPoint, out Exception? exception)
        {
            bool bound = Socket.TryBind(endPoint, out exception);

            if (bound)
            {
                ReadOnlyEndPoint readOnlyEndPoint = ReadOnlyEndPoint.GetOrAdd(endPoint);

                BoundListeners.IfSome(OnSomeBoundListeners, readOnlyEndPoint);
            }
            else
            {
                FailedToBindListeners.IfSome(OnSomeFailedToBindListeners, (endPoint, exception!));
            }

            return bound;
        }

        public bool TryClose(out Exception? exception)
        {
            bool closed = Socket.TryClose(out exception);

            if (closed)
                ClosedListeners.IfSome(OnSomeClosedListeners);
            else
                FailedToCloseListeners.IfSome(OnSomeFailedToCloseListeners, exception!);

            return closed;
        }

        protected abstract void OnSomeBoundListeners(BoundHandler<TProtocol> handler, ReadOnlyEndPoint endPoint);

        protected abstract void OnSomeFailedToBindListeners(FailedToBindHandler<TProtocol> handler, (EndPoint EndPoint, Exception Exception) context);

        protected abstract void OnSomePacketReceivedListeners(PacketReceivedHandler<TProtocol> handler, (ReadOnlyEndPoint EndPoint, Packet Packet) context);

        protected abstract void OnSomeFailedToReceiveListeners(FailedToReceiveHandler<TProtocol> handler, Exception exception);

        protected abstract void OnSomeFailedToSendListeners(FailedToSendHandler<TProtocol> handler, Exception exception);

        protected abstract void OnSomeClosedListeners(ClosedHandler<TProtocol> handler);

        protected abstract void OnSomeFailedToCloseListeners(FailedToCloseHandler<TProtocol> handler, Exception exception);

        protected static ConcurrentKeyedPool<int, Packet> OnPacketPoolMissing()
            => new ConcurrentKeyedPool<int, Packet>();

        protected static Packet AcquirePacket(int size)
        {
            int packetSize = size.GetBucketValue();
            Packet packet = PacketPool.Acquire(packetSize, OnPacketMissing);

            return packet;
        }

        protected static void ReleasePacket(Packet packet)
        {
            int packetSize = packet.Buffer.Length.GetBucketValue();

            PacketPool.Release(packetSize, packet);
        }

        protected static Packet OnPacketMissing(int size)
            => new Packet(size);
    }
}
