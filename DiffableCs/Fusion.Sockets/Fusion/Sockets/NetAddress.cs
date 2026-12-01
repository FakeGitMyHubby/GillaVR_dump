namespace Fusion.Sockets;

public struct NetAddress : NativeArray<GPUDrivenMaterialData>
{
	private sealed class <>c__DisplayClass15_0`1
	{
		public Action<int, T> callback; //Field offset: 0x0

		public <>c__DisplayClass15_0`1() { }

		internal void <RegisterPackageCallback>b__0(int actor, IMessage msg) { }

	}

	public sealed class EqualityComparer : T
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
		 get { } //Length: 12
	}

	public bool HasAddress
	{
		 get { } //Length: 204
	}

	public bool IsIPv4
	{
		 get { } //Length: 116
	}

	public bool IsIPv6
	{
		 get { } //Length: 132
	}

	public bool IsRelayAddr
	{
		 get { } //Length: 92
	}

	public bool IsValid
	{
		 get { } //Length: 220
	}

	private static NetAddress() { }

	public static NetAddress Any(ushort port = null) { }

	public static NetAddress AnyIPv6(ushort port = null) { }

	public static NetAddress CreateFromIpPort(string ip, ushort port) { }

	public override bool Equals(object obj) { }

	public bool Equals(NetAddress other) { }

	public static NetAddress FromActorId(int actorId) { }

	public int get_ActorId() { }

	public bool get_HasAddress() { }

	public bool get_IsIPv4() { }

	public bool get_IsIPv6() { }

	public bool get_IsRelayAddr() { }

	public bool get_IsValid() { }

	public override int GetHashCode() { }

	internal static ulong Hash64(NetAddress address) { }

	public static bool IsPrivateIp(NetAddress netAddress) { }

	public static NetAddress LocalhostIPv4(ushort port = null) { }

	public static NetAddress LocalhostIPv6(ushort port = null) { }

	internal void Serialize(BitStream stream) { }

	public override string ToString() { }

}

