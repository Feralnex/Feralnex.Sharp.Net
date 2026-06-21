using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Exceptions;
using Feralnex.Sharp.Net.Configurations;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;
using Feralnex.Sharp.Net.Exceptions;
using Feralnex.Sharp.Net.Sockets;
using Feralnex.Sharp.Threading;
using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Net.Communication.Protocols
{
    public partial class TCP : Protocol<TCP>
    {
        public event ConnectedHandler<TCP> Connected
        {
            add => _connectedListeners.Add(value);
            remove => _connectedListeners.Remove(value);
        }
        public event FailedToConnectHandler<TCP> FailedToConnect
        {
            add => _failedToConnectListeners.Add(value);
            remove => _failedToConnectListeners.Remove(value);
        }
        public event DisconnectedHandler<TCP> Disconnected
        {
            add => _disconnectedListeners.Add(value);
            remove => _disconnectedListeners.Remove(value);
        }
        public event FailedToDisconnectHandler<TCP> FailedToDisconnect
        {
            add => _failedToDisconnectListeners.Add(value);
            remove => _failedToDisconnectListeners.Remove(value);
        }

        private References<ConnectedHandler<TCP>> _connectedListeners;
        private References<FailedToConnectHandler<TCP>> _failedToConnectListeners;
        private References<DisconnectedHandler<TCP>> _disconnectedListeners;
        private References<FailedToDisconnectHandler<TCP>> _failedToDisconnectListeners;

        private readonly Client _client;
        private readonly byte[] _receiveBuffer;
        private readonly Accumulator _accumulator;

        protected override Client Socket => _client;

        public Gate IsReceiving { get; private set; }
        public bool IsConnected => _client.Connected;

        protected TCP(Client client, int bufferSize, bool inBigEndian) : base(inBigEndian)
        {
            _connectedListeners = new References<ConnectedHandler<TCP>>();
            _failedToConnectListeners = new References<FailedToConnectHandler<TCP>>();
            _disconnectedListeners = new References<DisconnectedHandler<TCP>>();
            _failedToDisconnectListeners = new References<FailedToDisconnectHandler<TCP>>();

            _receiveBuffer = new byte[bufferSize];
            _accumulator = new Accumulator(inBigEndian);

            _client = client;
            IsReceiving = Gate.Closed;
        }

        public static bool TryCreate(AddressFamily addressFamily, int bufferSize, bool inBigEndian, out TCP? tcp, out Exception? exception)
        {
            Configuration configuration = addressFamily == AddressFamily.IPv6
                ? Configuration.IPv6(SocketType.Stream, ProtocolType.TCP)
                : Configuration.IPv4(SocketType.Stream, ProtocolType.TCP);
            bool clientCreated = Client.TryCreate(configuration, out Client? client, out exception);

            if (clientCreated)
            {
                bool optionsSet = client!.TrySetOption(ProtocolType.Socket, SocketOption.RcvBuf, bufferSize, sizeof(int), out exception)
                    && client!.TrySetOption(ProtocolType.Socket, SocketOption.SndBuf, bufferSize, sizeof(int), out exception);

                if (!optionsSet)
                {
                    if (!client.TryClose(out Exception? closeException))
                    {
                        PlatformException castedSetOptionException = Unsafe.As<PlatformException>(exception)!;
                        PlatformException castedCloseException = Unsafe.As<PlatformException>(closeException!);

                        exception = new PlatformException(castedSetOptionException.Code | castedCloseException.Code, string.Join(Environment.NewLine, castedSetOptionException.Message, castedCloseException.Message));
                    }

                    clientCreated = false;
                }
            }

            tcp = clientCreated
                ? new TCP(client!, bufferSize, inBigEndian)
                : default;

            return clientCreated;
        }

        public static bool TryCreate(Client client, int bufferSize, bool inBigEndian, out TCP? tcp, out Exception? exception)
        {
            bool optionsSet = client!.TrySetOption(ProtocolType.Socket, SocketOption.RcvBuf, bufferSize, sizeof(int), out exception)
                    && client!.TrySetOption(ProtocolType.Socket, SocketOption.SndBuf, bufferSize, sizeof(int), out exception);

            if (!optionsSet)
            {
                if (!client.TryClose(out Exception? closeException))
                {
                    PlatformException castedSetOptionException = Unsafe.As<PlatformException>(exception)!;
                    PlatformException castedCloseException = Unsafe.As<PlatformException>(closeException!);

                    exception = new PlatformException(castedSetOptionException.Code | castedCloseException.Code, string.Join(Environment.NewLine, castedSetOptionException.Message, castedCloseException.Message));
                }
            }

            tcp = optionsSet
                ? new TCP(client!, bufferSize, inBigEndian)
                : default;

            return optionsSet;
        }

        public ValueTask<bool> BeginConnect(ReadOnlyEndPoint endPoint)
            => _client.BeginConnect(endPoint, ConnectCallback, OnFailedToConnect);

        public ValueTask<bool> BeginDisconnect()
            => _client.BeginShutdown(DisconnectCallback, OnFailedToDisconnect);

        public ValueTask<int> BeginReceive()
        {
            ValueTask<int> task = _client.BeginReceive(_receiveBuffer, _receiveBuffer.Length, default, ReceiveCallback, OnFailedToReceive);

            IsReceiving = Gate.Open;

            return task;
        }

        public ValueTask<int> BeginSend(Packet packet)
        {
            ValueTask<int> task = _client.BeginSend(packet.Buffer, packet.Length, default, default, OnFailedToSend);

            task.GetAwaiter().OnCompleted(OnAfterBeginSend, packet);

            return task;
        }

        private void ConnectCallback(Client client, ReadOnlyEndPoint remoteEndPoint)
        {
            client.BeginReceive(_receiveBuffer, _receiveBuffer.Length, default, ReceiveCallback, OnFailedToReceive);

            IsReceiving = Gate.Open;

            _connectedListeners.IfSome(OnSomeConnectedListeners, remoteEndPoint);
        }

        private void OnFailedToConnect(Socket socket, Exception exception)
            => _failedToConnectListeners.IfSome(OnSomeFailedToConnectListeners, exception);

        private void DisconnectCallback(Client client)
        {
            IsReceiving = Gate.Closed;

            _disconnectedListeners.IfSome(OnSomeDisconnectedListeners);
        }

        private void OnFailedToDisconnect(Socket socket, Exception exception)
            => _failedToDisconnectListeners.IfSome(OnSomeFailedToDisconnectListeners, exception);

        private void ReceiveCallback(Socket socket, ReadOnlyEndPoint remoteEndPoint, byte[] buffer, int bytesTranferred)
        {
            if (!IsConnected)
                return;

            if (bytesTranferred == 0)
            {
                BeginDisconnect();

                return;
            }

            ReadOnlySpan<byte> span = new ReadOnlySpan<byte>(_receiveBuffer, 0, bytesTranferred);
            _accumulator.Add(span);
            ProcessData(remoteEndPoint);

            _client.BeginReceive(_receiveBuffer, _receiveBuffer.Length, default, ReceiveCallback, OnFailedToReceive);
        }

        private void OnFailedToReceive(Socket socket, Exception exception)
        {
            IsReceiving = Gate.Closed;

            FailedToReceiveListeners?.IfSome(OnSomeFailedToReceiveListeners, exception);
        }

        private void OnFailedToSend(Socket socket, Exception exception)
            => FailedToSendListeners.IfSome(OnSomeFailedToSendListeners, exception);

        private static void OnAfterBeginSend(object? state)
        {
            Packet packet = Unsafe.As<Packet>(state)!;

            PacketPool.Release(packet.Buffer.Length, packet);
        }

        private void ProcessData(ReadOnlyEndPoint remoteEndPoint)
        {
            while (_accumulator.ContainsCompleteData())
            {
                if (_accumulator.TryGetDataLength(out int length))
                {
                    Packet packet = AcquirePacket(length);
                    packet.ReadPosition = sizeof(int);
                    packet.WritePosition = 0;

                    if (_accumulator.TryExtractData(packet.Buffer))
                    {
                        packet.Length = length;
                        PacketReceivedListeners.IfSome(OnSomePacketReceivedListeners, (remoteEndPoint, packet));
                    }
                    else
                    {
                        PacketPool.Release(packet.Buffer.Length, packet);
                    }
                }
            }
        }

        private void OnSomeConnectedListeners(ConnectedHandler<TCP> handler, ReadOnlyEndPoint endPoint)
            => handler(this, endPoint);

        private void OnSomeFailedToConnectListeners(FailedToConnectHandler<TCP> handler, Exception exception)
        {
            ConnectionException failedToConnectException = Unsafe.As<ConnectionException>(exception);

            handler(this, failedToConnectException.EndPoint, exception);
        }

        protected override void OnSomeBoundListeners(BoundHandler<TCP> handler, ReadOnlyEndPoint endPoint)
            => handler(this, endPoint);

        protected override void OnSomeFailedToBindListeners(FailedToBindHandler<TCP> handler, (EndPoint EndPoint, Exception Exception) context)
            => handler(this, context.EndPoint, context.Exception);

        private void OnSomeDisconnectedListeners(DisconnectedHandler<TCP> handler)
            => handler(this);

        private void OnSomeFailedToDisconnectListeners(FailedToDisconnectHandler<TCP> handler, Exception exception)
            => handler(this, exception);

        protected override void OnSomePacketReceivedListeners(PacketReceivedHandler<TCP> handler, (ReadOnlyEndPoint EndPoint, Packet Packet) context)
        {
            IncomingPacket incomingPacket = context.Packet;

            handler(this, context.EndPoint, incomingPacket);

            ReleasePacket(context.Packet);
        }

        protected override void OnSomeFailedToReceiveListeners(FailedToReceiveHandler<TCP> handler, Exception exception)
            => handler(this, exception);

        protected override void OnSomeFailedToSendListeners(FailedToSendHandler<TCP> handler, Exception exception)
            => handler(this, exception);

        protected override void OnSomeClosedListeners(ClosedHandler<TCP> handler)
            => handler(this);

        protected override void OnSomeFailedToCloseListeners(FailedToCloseHandler<TCP> handler, Exception exception)
              => handler(this, exception);
    }
}
