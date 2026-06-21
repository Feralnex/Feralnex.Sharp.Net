# About
Feralnex.Sharp.Net is a low-level networking library built in C# that provides direct access to platform-specific socket and endpoint configurations. It leverages unsafe code, native memory, and function pointers to deliver high-performance networking primitives while maintaining a managed interface.

## Dependencies
Sharp.Net builds upon several foundational libraries:

- [Feralnex.Sharp](https://github.com/Feralnex/Feralnex.Sharp)
- [Feralnex.Sharp.Collections](https://github.com/Feralnex/Feralnex.Sharp.Collections)
- [Feralnex.Sharp.Exceptions](https://github.com/Feralnex/Feralnex.Sharp.Exceptions)
- [Feralnex.Sharp.Threading](https://github.com/Feralnex/Feralnex.Sharp.Threading)

## Build & Test
```bash
dotnet build Feralnex.Sharp.Net.sln
dotnet test Feralnex.Sharp.Net.Tests/Feralnex.Sharp.Net.Tests.csproj
```

## Project Structure

| Path | Contents |
|------|----------|
| `Feralnex.Sharp.Net/` | Library source |
| `Feralnex.Sharp.Net/Communication/` | High-level protocols (TCP, UDP), packets, server |
| `Feralnex.Sharp.Net/Configurations/` | Platform socket config (IPv4/IPv6) |
| `Feralnex.Sharp.Net/EndPoints/` | EndPoint hierarchy with `ReadOnly*` variants |
| `Feralnex.Sharp.Net/Enums/` | Address families, socket types, options |
| `Feralnex.Sharp.Net/Exceptions/` | Custom exceptions |
| `Feralnex.Sharp.Net/Extensions/` | Extension methods on socket contexts |
| `Feralnex.Sharp.Net/Localization/` | `.resx` files (English + Polish) |
| `Feralnex.Sharp.Net/PacketHub/` | Packet routing to typed handlers |
| `Feralnex.Sharp.Net/Sockets/` | Raw socket primitives, contexts, IO handle |
| `Feralnex.Sharp.Net.Tests/` | xUnit tests |
| `Feralnex.Sharp.Net.sln` | Solution file |

## Configuration
The `Configuration` class abstracts platform-specific socket details. It uses unmanaged function pointers to allocate configurations and retrieve offsets for address family, socket type, and protocol.

```csharp
public static Configuration IPv4(SocketType socketType)
{
    Key key = new Key(AddressFamily.IPv4, socketType, Protocol.IP);
    return Cache.GetOrAdd(key, IPv4Configuration.Create);
}

public static Configuration IPv6(SocketType socketType, Protocol protocol)
{
    Key key = new Key(AddressFamily.IPv6, socketType, protocol);
    return Cache.GetOrAdd(key, IPv6Configuration.Create);
}
```

## EndPoints
Endpoints provide direct access to native memory buffers representing network addresses. The hierarchy supports IPv4, IPv6, IP-agnostic, and read-only variants.

```csharp
public unsafe ushort AddressFamily
{
    get => Pointer.DangerousToUInt16(Content, AddressFamilyOffset);
    private set => Pointer.DangerousInsert(Content, AddressFamilyOffset, value);
}
```

### IPv4EndPoint
Supports `TryCreate(string, ushort, ...)` parsing and predefined constants (`Any`, `Loopback`).

### IPv6EndPoint
Supports flow information and scope identifiers.

## Sockets

### Socket
The `Socket` class is the foundation. It manages native socket descriptors, initialization, binding, connecting, sending, and receiving. Integrates with platform-specific APIs via function pointers.

### Client (Connection-Oriented)
Client sockets connect to a remote listener for reliable streaming communication.

```csharp
Configuration configuration = Configuration.IPv4(SocketType.Stream);
bool clientCreated = Client.TryCreate(configuration, out Client? client, out Exception? exception);

if (clientCreated)
{
    // Bind (auto or specific endpoint)
    bool bound = client.TryBind(out Exception? bindException);

    // Synchronous connect
    bool connected = client.TryConnect(endPoint, out Exception? connectException);

    // Asynchronous connect
    await client.BeginConnect(endPoint, onConnected, onError);

    // Send / receive
    bool sent = client.TrySend(data, 0, out Exception? sendException);
    bool received = client.TryReceive(ref data, 0, out Exception? receiveException);

    client.TryClose(out Exception? closeException);
}
```

### Listener (Connection-Oriented Server)
`Client.Listener` accepts incoming connections synchronously or asynchronously.

```csharp
bool listenerCreated = Client.Listener.TryCreate(configuration, out Client.Listener? listener, out _);
bool bound = listener.TryBind(endPoint, out _);
bool listening = listener.TryListen(1000, out _);

// Synchronous accept
bool accepted = listener.TryAccept(out Client? remoteClient, out _);

// Asynchronous accept (IOCP)
listener.BeginAccept(onAccepted, onError);
```

### Node (Connectionless)
The `Node` class provides connectionless send/receive (UDP-like) with `TrySendTo`, `TryReceiveFrom`, and async variants.

## Communication Protocols

### Protocol\<T\> (Base Class)
All high-level protocols inherit from `Protocol<TProtocol>`, providing:
- Event-driven model (`Connected`, `Disconnected`, `PacketReceived`, etc.)
- `TryBind(ReadOnlyEndPoint, ...)`, `TryClose(...)`
- Packet pooling via `PacketPool`
- `TryBind` fires `Bound` / `FailedToBind` events

### TCP
The `TCP` class wraps a `Client` with an event-driven interface and automatic packet framing.

```csharp
bool tcpCreated = TCP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out TCP? tcp, out _);

tcp.Connected += (sender, endPoint) => Console.WriteLine("Connected");
tcp.FailedToConnect += (sender, endPoint, ex) => Console.WriteLine($"Failed: {ex}");
tcp.Disconnected += (sender) => Console.WriteLine("Disconnected");
tcp.PacketReceived += (sender, endPoint, packet) => Console.WriteLine("Received packet");
tcp.FailedToReceive += (sender, ex) => Console.WriteLine($"Receive error: {ex}");
tcp.FailedToSend += (sender, ex) => Console.WriteLine($"Send error: {ex}");

// Connect asynchronously
await tcp.BeginConnect(endPoint);

// Send a packet
Packet packet = AcquirePacket(payloadSize);
packet.Write(value, inBigEndian);
packet.Length = payloadSize;
await tcp.BeginSend(packet);

// Start receiving
await tcp.BeginReceive();
```

**TCP.Listener** — an `IHostedService` that accepts connections and wraps them in `TCP` instances.

```csharp
// Via DI with Host.CreateDefaultBuilder()
services.Configure<TCP.Options>(context.Configuration.GetSection("TCP"));
services.Configure<ByteOrderOptions>(context.Configuration.GetSection("ByteOrder"));
services.AddHostedService<TCP.Listener>();
```

### UDP
The `UDP` class wraps a `Node` with an event-driven interface. `UDP.Peer` is an `IHostedService` that binds and listens.

```csharp
bool udpCreated = UDP.TryCreate(AddressFamily.IPv4, bufferSize, inBigEndian, out UDP? udp, out _);

udp.PacketReceived += (sender, endPoint, packet) => Console.WriteLine("Received datagram");
udp.FailedToReceive += (sender, ex) => Console.WriteLine($"Receive error: {ex}");
udp.FailedToSend += (sender, ex) => Console.WriteLine($"Send error: {ex}");

// Send
Packet packet = AcquirePacket(dataSize);
packet.Write(value, inBigEndian);
packet.Length = dataSize;
await udp.BeginSendTo(endPoint, packet);
```

## Packets
`Packet` provides structured read/write access to a pooled byte buffer with `Write<T>` for unmanaged types, strings, and `BigInteger`.

```csharp
Packet packet = new Packet(capacity);
packet.Write((int)value, inBigEndian);     // unmanaged type
packet.Write("text", inBigEndian);          // string (length-prefixed)
packet.Write(bigInteger, inBigEndian);      // BigInteger
packet.Length = totalWrittenBytes;
```

## PacketHub
`PacketHub<TKey>` routes incoming packets to registered `IPacketHandler<TCP>` and `IPacketHandler<UDP>` handlers based on a typed key. It is an `IHostedService`.

## Server
The `Server` class orchestrates a TCP listener and UDP peer using a `PacketHub` to dispatch incoming data.

## Error Handling
Custom exceptions provide clear error reporting:

- **IPAddressFormatException** – invalid IP address string.
- **NotConnectedException** – socket operation attempted without a connection.
- **ConnectionException** – wraps a failed connection attempt with the remote endpoint.
- **NotBoundException** – socket operation attempted without binding.

## Localization
Resx files provide English and Polish translations for communication, exception, and service messages. Built-in `CommunityToolkit.HighPerformance` is used for span-based memory operations.
