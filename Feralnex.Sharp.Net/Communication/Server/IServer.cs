using Feralnex.Sharp.Net.Communication.Protocols;
using Feralnex.Sharp.Net.EndPoints;

namespace Feralnex.Sharp.Net.Services
{
    public interface IServer
    {
        event IncomingConnectionHandler<TCP> IncomingConnection;
        event PacketReceivedHandler<TCP> TCPPacketReceived;
        event FailedToReceiveHandler<TCP> TCPFailedToReceive;
        event PacketReceivedHandler<UDP> UDPPacketReceived;
        event FailedToReceiveHandler<UDP> UDPFailedToReceive;
        event FailedToSendHandler<TCP> TCPFailedToSend;
        event FailedToSendHandler<UDP> UDPFailedToSend;
        event DisconnectedHandler<TCP> Diconnected;
        event FailedToDisconnectHandler<TCP> FailedToDisconnect;
        event ClosedHandler<TCP> Closed;
        event FailedToCloseHandler<TCP> FailedToClose;

        void BeginSendTo(byte[] buffer, int length, ReadOnlyEndPoint endPoint);
    }
}
