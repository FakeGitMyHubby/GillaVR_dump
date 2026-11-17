namespace Oculus.Platform.Models;

[Preserve]
public class NetSyncSetSessionPropertyResult
{
	[CompilerGenerated]
	private NetSyncSession <Session>k__BackingField; //Field offset: 0x10

	[JsonProperty("session")]
	[Preserve]
	public NetSyncSession Session
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetSyncSetSessionPropertyResult() { }

	[CompilerGenerated]
	public NetSyncSession get_Session() { }

	[CompilerGenerated]
	public void set_Session(NetSyncSession value) { }

	public string ToJson() { }

}

