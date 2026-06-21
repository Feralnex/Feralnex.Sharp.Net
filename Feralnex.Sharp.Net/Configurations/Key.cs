namespace Feralnex.Sharp.Net.Configurations
{
    public abstract partial class Configuration
    {
        public readonly record struct Key(ushort AddressFamily, int SocketType, int Protocol);
    }
}
