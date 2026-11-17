namespace Fusion.Sockets;

public struct NetAddress : T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0`1
	{
		public Action<int, K> callback; //Field offset: 0x0

		public <>c__DisplayClass15_0`1() { }

		internal void <RegisterPackageCallback>b__0(int actor, IMessage msg) { }

	}

	public sealed class EqualityComparer : IEnumerable<KeyValue<TKey, TValue>>
	{

		public EqualityComparer() { }

		public bool Equals(NetAddress x, NetAddress y) { }

		public int GetHashCode(NetAddress obj) { }

	}

	internal static NetAddress AnyIPv4Addr; //Field offset: 0x0
	internal static NetAddress AnyIPv6Addr; //Field offset: 0x18
	internal Address NativeAddress; //Field offset: 0x0
	internal ulong Block0; //Field offset: 0x0
	internal ulong Block1; //Field offset: 0x8
	internal ulong Block2; //Field offset: 0x10
	private int _actorId; //Field offset: 0x14

	public int ActorId
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public bool HasAddress
	{
		[IsReadOnly]
		 get { } //Length: 204
	}

	public bool IsIPv4
	{
		[IsReadOnly]
		 get { } //Length: 116
	}

	public bool IsIPv6
	{
		[IsReadOnly]
		 get { } //Length: 132
	}

	public bool IsRelayAddr
	{
		[IsReadOnly]
		 get { } //Length: 92
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 220
	}

	private static NetAddress() { }

	public static NetAddress Any(ushort port = null) { }

	public static NetAddress AnyIPv6(ushort port = null) { }

	public static NetAddress CreateFromIpPort(string ip, ushort port) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool Equals(NetAddress other) { }

	public static NetAddress FromActorId(int actorId) { }

	[IsReadOnly]
	public int get_ActorId() { }

	[IsReadOnly]
	public bool get_HasAddress() { }

	[IsReadOnly]
	public bool get_IsIPv4() { }

	[IsReadOnly]
	public bool get_IsIPv6() { }

	[IsReadOnly]
	public bool get_IsRelayAddr() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	internal static ulong Hash64(NetAddress address) { }

	public static bool IsPrivateIp(NetAddress netAddress) { }

	public static NetAddress LocalhostIPv4(ushort port = null) { }

	public static NetAddress LocalhostIPv6(ushort port = null) { }

	internal void Serialize(BitStream stream) { }

	[IsReadOnly]
	public override string ToString() { }

}

