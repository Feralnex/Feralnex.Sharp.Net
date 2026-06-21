namespace Feralnex.Sharp.Net.Communication.Protocols
{
    public partial class TCP
    {
        public class Options
        {
            public ushort Port { get; init; }
            public int PendingQueue { get; init; }
            public int BufferSize { get; init; }
        }
    }
}
