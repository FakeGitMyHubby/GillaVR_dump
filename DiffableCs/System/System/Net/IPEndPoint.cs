namespace System.Net;

public class IPEndPoint : EndPoint
{
	public const int MinPort = null; //Field offset: 0x0
	public const int MaxPort = null; //Field offset: 0x0
	internal const int AnyPort = null; //Field offset: 0x0
	internal static IPEndPoint Any; //Field offset: 0x0
	internal static IPEndPoint IPv6Any; //Field offset: 0x8
	private IPAddress _address; //Field offset: 0x10
	private int _port; //Field offset: 0x18

	public IPAddress Address
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override AddressFamily AddressFamily
	{
		 get { } //Length: 40
	}

	public int Port
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	private static IPEndPoint() { }

	public IPEndPoint(long address, int port) { }

	public IPEndPoint(IPAddress address, int port) { }

	public override EndPoint Create(SocketAddress socketAddress) { }

	public override bool Equals(object comparand) { }

	public IPAddress get_Address() { }

	public override AddressFamily get_AddressFamily() { }

	public int get_Port() { }

	public override int GetHashCode() { }

	public override SocketAddress Serialize() { }

	public void set_Address(IPAddress value) { }

	public void set_Port(int value) { }

	public override string ToString() { }

}

