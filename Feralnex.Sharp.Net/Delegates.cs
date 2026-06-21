using Feralnex.Sharp.Net.Communication;
using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Sockets;
using Feralnex.Sharp.Net.Sockets.Contexts;
using System;

namespace Feralnex.Sharp.Net
{
    public delegate void ListenerCallback(out Client? client, out Exception? exception);
    public delegate void ClientCallback(byte[] buffer, int length, int flags, out int bytesTranferred, out Exception? exception);
    public delegate void ShutdownCallback(Client client);
    public delegate void ConnectCallback(Client client, ReadOnlyEndPoint remoteEndPoint);
    public delegate void AcceptCallback(Client.Listener listener, Client client);
    public delegate void TransferCallback(Socket socket, ReadOnlyEndPoint remoteEndPoint, byte[] buffer, int bytesTranferred);
    public delegate void ErrorCallback(Socket socket, Exception exception);
    public delegate void CompletionCallback<TSocketContext>(TSocketContext socketContext) where TSocketContext : SocketContext;

    public unsafe delegate long GetInt64(byte* source, int index);
    public unsafe delegate void SetInt64(byte* source, int index, long value);
    public unsafe delegate ulong GetUInt64(byte* source, int index);
    public unsafe delegate void SetUInt64(byte* source, int index, ulong value);

    public delegate void ConnectedHandler<TSender>(TSender sender, ReadOnlyEndPoint remoteEndPoint) where TSender : Protocol<TSender>;
    public delegate void BoundHandler<TSender>(TSender sender, ReadOnlyEndPoint localEndPoint) where TSender : Protocol<TSender>;
    public delegate void PacketReceivedHandler<TSender>(TSender sender, ReadOnlyEndPoint remoteEndPoint, IncomingPacket packet) where TSender : Protocol<TSender>;
    public delegate void DisconnectedHandler<TSender>(TSender sender) where TSender : Protocol<TSender>;
    public delegate void ClosedHandler<TSender>(TSender sender) where TSender : Protocol<TSender>;
    public delegate void FailedToConnectHandler<TSender>(TSender sender, ReadOnlyEndPoint remoteEndPoint, Exception exception) where TSender : Protocol<TSender>;
    public delegate void FailedToBindHandler<TSender>(TSender sender, ReadOnlyEndPoint localEndPoint, Exception exception) where TSender : Protocol<TSender>;
    public delegate void FailedToSendHandler<TSender>(TSender sender, Exception exception) where TSender : Protocol<TSender>;
    public delegate void FailedToReceiveHandler<TSender>(TSender sender, Exception exception) where TSender : Protocol<TSender>;
    public delegate void FailedToDisconnectHandler<TSender>(TSender sender, Exception exception) where TSender : Protocol<TSender>;
    public delegate void FailedToCloseHandler<TSender>(TSender sender, Exception exception) where TSender : Protocol<TSender>;
    public delegate void IncomingConnectionHandler<TSender>(TSender sender) where TSender : Protocol<TSender>;
}