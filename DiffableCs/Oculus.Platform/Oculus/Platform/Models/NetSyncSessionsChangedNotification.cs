namespace Oculus.Platform.Models;

[Preserve]
public class NetSyncSessionsChangedNotification
{
	[CompilerGenerated]
	private long <ConnectionId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private NetSyncSessionList <Sessions>k__BackingField; //Field offset: 0x18

	[JsonProperty("connection_id")]
	[Preserve]
	public long ConnectionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("sessions")]
	[Preserve]
	public NetSyncSessionList Sessions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetSyncSessionsChangedNotification() { }

	[CompilerGenerated]
	public long get_ConnectionId() { }

	[CompilerGenerated]
	public NetSyncSessionList get_Sessions() { }

	[CompilerGenerated]
	public void set_ConnectionId(long value) { }

	[CompilerGenerated]
	public void set_Sessions(NetSyncSessionList value) { }

	public string ToJson() { }

}

