namespace Photon.Realtime;

public class Region
{
	private string <Code>k__BackingField; //Field offset: 0x10
	private string <Cluster>k__BackingField; //Field offset: 0x18
	private string <HostAndPort>k__BackingField; //Field offset: 0x20
	private int <Ping>k__BackingField; //Field offset: 0x28

	public string Cluster
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string Code
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string HostAndPort
	{
		 get { } //Length: 8
		protected internal set { } //Length: 8
	}

	public int Ping
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool WasPinged
	{
		 get { } //Length: 20
	}

	public Region(string code, string address) { }

	public string get_Cluster() { }

	public string get_Code() { }

	public string get_HostAndPort() { }

	public int get_Ping() { }

	public bool get_WasPinged() { }

	private void set_Cluster(string value) { }

	private void set_Code(string value) { }

	protected internal void set_HostAndPort(string value) { }

	public void set_Ping(int value) { }

	private void SetCodeAndCluster(string codeAsString) { }

	public override string ToString() { }

	public string ToString(bool compact = null) { }

}

