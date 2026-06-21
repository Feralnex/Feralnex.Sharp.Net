using Feralnex.Sharp.Net.EndPoints;

namespace Feralnex.Sharp.Net.Sockets.Contexts
{
    public class ClientContext : TransferContext<int, ClientContext, TransferCallback>
    {
        public ReadOnlyEndPoint? EndPoint { get; set; }

        public ClientContext() : base() { }

        protected ClientContext(nint pointer) : base(pointer) { }

        protected override void OnCompleted()
            => CompletionCallback!(this);
    }
}
