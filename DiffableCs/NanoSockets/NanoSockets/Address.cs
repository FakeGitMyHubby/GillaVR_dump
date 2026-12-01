namespace NanoSockets;

public struct Address : PlayFabRequestEvent<ReportItemRequest>
{
	public ulong _address0; //Field offset: 0x0
	public ulong _address1; //Field offset: 0x8
	public ushort Port; //Field offset: 0x10

	public static Address Any(ushort port = null) { }

	public static Address CreateFromIpPort(string ip, ushort port) { }

	public bool Equals(Address other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static Address LocalhostIPv4(ushort port = null) { }

	public override string ToString() { }

}

