using Feralnex.Sharp.Net.EndPoints;
using Feralnex.Sharp.Net.Enums;

namespace Feralnex.Sharp.Net.Configurations
{
    public abstract partial class Configuration
    {
        private class IPv6Configuration : Configuration
        {
            public IPv6Configuration(Key key) : base(key) { }

            public static Configuration Create(Key key)
                => new IPv6Configuration(key);

            public override IPv6EndPoint AcquireEndPoint()
                => IPv6EndPoint.Acquire();
        }

        public static Configuration IPv6(SocketType socketType)
        {
            Key key = new Key(AddressFamily.IPv6, socketType, ProtocolType.IP);

            return Cache.GetOrAdd(key, IPv6Configuration.Create);
        }

        public static Configuration IPv6(SocketType socketType, ProtocolType protocolType)
        {
            Key key = new Key(AddressFamily.IPv6, socketType, protocolType);

            return Cache.GetOrAdd(key, IPv6Configuration.Create);
        }
    }
}
