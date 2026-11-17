namespace System.Net;

public class DnsEndPoint : EndPoint
{
	private string m_Host; //Field offset: 0x10
	private int m_Port; //Field offset: 0x18
	private AddressFamily m_Family; //Field offset: 0x1C

	public override AddressFamily AddressFamily
	{
		 get { } //Length: 8
	}

	public string Host
	{
		 get { } //Length: 8
	}

	public int Port
	{
		 get { } //Length: 8
	}

	public DnsEndPoint(string host, int port) { }

	public DnsEndPoint(string host, int port, AddressFamily addressFamily) { }

	public override bool Equals(object comparand) { }

	public override AddressFamily get_AddressFamily() { }

	public string get_Host() { }

	public int get_Port() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

