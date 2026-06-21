using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;

namespace Feralnex.Sharp.Net.Configurations
{
    public abstract partial class Configuration
    {
        private class IPv4Configuration : Configuration
        {
            public IPv4Configuration(Key key) : base(key) { }

            public static Configuration Create(Key key)
                => new IPv4Configuration(key);

            public override IPv4EndPoint AcquireEndPoint()
                => IPv4EndPoint.Acquire();
        }

        public static Configuration IPv4(SocketType socketType)
        {
            Key key = new Key(AddressFamily.IPv4, socketType, ProtocolType.IP);

            return Cache.GetOrAdd(key, IPv4Configuration.Create);
        }

        public static Configuration IPv4(SocketType socketType, ProtocolType protocolType)
        {
            Key key = new Key(AddressFamily.IPv4, socketType, protocolType);

            return Cache.GetOrAdd(key, IPv4Configuration.Create);
        }
    }
}
