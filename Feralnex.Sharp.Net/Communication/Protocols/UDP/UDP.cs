using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Sockets;
using Feralnex.Sharp.Threading;
using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Net.Communication.Protocols
{
    public partial class UDP : Protocol<UDP>
    {
        private Node _node;
        private byte[] _receiveBuffer;

        protected override Node Socket => _node;

        public Gate IsReceiving { get; private set; }

        protected UDP(Node node, int bufferSize, bool inBigEndian) : base(inBigEndian)
        {
            _receiveBuffer = new byte[bufferSize];

            _node = node;
            IsReceiving = Gate.Closed;
        }

        protected UDP(Node node,
            int bufferSize,
            bool inBigEndian,
            References<PacketReceivedHandler<UDP>> packetReceivedListeners,
            References<FailedToReceiveHandler<UDP>> failedToReceiveListeners,
            References<FailedToSendHandler<UDP>> failedToSendListeners)
            : base(inBigEndian, packetReceivedListeners, failedToReceiveListeners, failedToSendListeners)
        {
            _receiveBuffer = new byte[bufferSize];

            _node = node;
            IsReceiving = Gate.Closed;
        }

        public static bool TryCreate(AddressFamily addressFamily, int bufferSize, bool inBigEndian, out UDP? udp, out Exception? exception)
        {
            Configuration configuration = addressFamily == AddressFamily.IPv6
                ? Configuration.IPv6(SocketType.Datagram, ProtocolType.UDP)
                : Configuration.IPv4(SocketType.Datagram, ProtocolType.UDP);
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out exception);

            if (nodeCreated)
            {
                bool optionsSet = node!.TrySetOption(ProtocolType.Socket, SocketOption.RcvBuf, bufferSize, sizeof(int), out exception)
                    && node!.TrySetOption(ProtocolType.Socket, SocketOption.SndBuf, bufferSize, sizeof(int), out exception);

                if (!optionsSet)
                {
                    if (!node.TryClose(out Exception? closeException))
                    {
                        PlatformException castedSetOptionException = Unsafe.As<PlatformException>(exception)!;
                        PlatformException castedCloseException = Unsafe.As<PlatformException>(closeException!);

                        exception = new PlatformException(castedSetOptionException.Code | castedCloseException.Code,
                            string.Join(Environment.NewLine, castedSetOptionException.Message, castedCloseException.Message));
                    }

                    nodeCreated = false;
                }
            }

            udp = nodeCreated
                ? new UDP(node!, bufferSize, inBigEndian)
                : default;

            return nodeCreated;
        }

        protected static bool TryCreate(AddressFamily addressFamily,
            int bufferSize,
            bool inBigEndian,
            References<PacketReceivedHandler<UDP>> packetReceivedListeners,
            References<FailedToReceiveHandler<UDP>> failedToReceiveListeners,
            References<FailedToSendHandler<UDP>> failedToSendListeners,
            out UDP? udp,
            out Exception? exception)
        {
            Configuration configuration = addressFamily == AddressFamily.IPv6
                ? Configuration.IPv6(SocketType.Datagram, ProtocolType.UDP)
                : Configuration.IPv4(SocketType.Datagram, ProtocolType.UDP);
            bool nodeCreated = Node.TryCreate(configuration, out Node? node, out exception);

            if (nodeCreated)
            {
                bool optionsSet = node!.TrySetOption(ProtocolType.Socket, SocketOption.RcvBuf, bufferSize, sizeof(int), out exception)
                    && node!.TrySetOption(ProtocolType.Socket, SocketOption.SndBuf, bufferSize, sizeof(int), out exception);

                if (!optionsSet)
                {
                    if (!node.TryClose(out Exception? closeException))
                    {
                        PlatformException castedSetOptionException = Unsafe.As<PlatformException>(exception)!;
                        PlatformException castedCloseException = Unsafe.As<PlatformException>(closeException!);

                        exception = new PlatformException(castedSetOptionException.Code | castedCloseException.Code,
                            string.Join(Environment.NewLine, castedSetOptionException.Message, castedCloseException.Message));
                    }

                    nodeCreated = false;
                }
            }

            udp = nodeCreated
                ? new UDP(node!, bufferSize, inBigEndian, packetReceivedListeners, failedToReceiveListeners, failedToSendListeners)
                : default;

            return nodeCreated;
        }

        public ValueTask<int> BeginReceiveFrom()
            => _node.BeginReceiveFrom(_receiveBuffer, _receiveBuffer.Length, default, ReceiveCallback, OnFailedToReceive);

        public ValueTask<int> BeginSendTo(byte[] buffer, int length, ReadOnlyEndPoint endPoint)
            => _node.BeginSendTo(buffer, length, default, endPoint, default, OnFailedToSend);

        private void ReceiveCallback(Socket socket, ReadOnlyEndPoint remoteEndPoint, byte[] buffer, int bytesTranferred)
        {
            ProcessData(remoteEndPoint, bytesTranferred);

            _node.BeginReceiveFrom(_receiveBuffer, _receiveBuffer.Length, default, ReceiveCallback, OnFailedToReceive);
        }

        private void OnFailedToReceive(Socket socket, Exception exception)
        {
            IsReceiving = Gate.Closed;

            FailedToReceiveListeners?.IfSome(OnSomeFailedToReceiveListeners, exception);
        }

        private void OnFailedToSend(Socket socket, Exception exception)
            => FailedToSendListeners.IfSome(OnSomeFailedToSendListeners, exception);

        private void ProcessData(ReadOnlyEndPoint remoteEndPoint, int length)
        {
            Packet packet = AcquirePacket(length);
            packet.ReadPosition = sizeof(int);
            packet.WritePosition = 0;

            packet.Length = length;

            PacketReceivedListeners.IfSome(OnSomePacketReceivedListeners, (remoteEndPoint, packet));
        }

        protected override void OnSomeBoundListeners(BoundHandler<UDP> handler, ReadOnlyEndPoint endPoint)
            => handler(this, endPoint);

        protected override void OnSomeFailedToBindListeners(FailedToBindHandler<UDP> handler, (EndPoint EndPoint, Exception Exception) context)
            => handler(this, context.EndPoint, context.Exception);

        protected override void OnSomePacketReceivedListeners(PacketReceivedHandler<UDP> handler, (ReadOnlyEndPoint EndPoint, Packet Packet) context)
        {
            IncomingPacket incomingPacket = context.Packet;

            handler(this, context.EndPoint, incomingPacket);

            ReleasePacket(context.Packet);
        }

        protected override void OnSomeFailedToReceiveListeners(FailedToReceiveHandler<UDP> handler, Exception exception)
            => handler(this, exception);

        protected override void OnSomeFailedToSendListeners(FailedToSendHandler<UDP> handler, Exception exception)
            => handler(this, exception);

        protected override void OnSomeClosedListeners(ClosedHandler<UDP> handler)
            => handler(this);

        protected override void OnSomeFailedToCloseListeners(FailedToCloseHandler<UDP> handler, Exception exception)
              => handler(this, exception);
    }
}
