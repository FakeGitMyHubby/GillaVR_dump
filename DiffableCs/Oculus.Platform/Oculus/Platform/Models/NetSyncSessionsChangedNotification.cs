namespace Oculus.Platform.Models;

public class NetSyncSessionsChangedNotification
{
	private long <ConnectionId>k__BackingField; //Field offset: 0x10
	private NetSyncSessionList <Sessions>k__BackingField; //Field offset: 0x18

	public long ConnectionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetSyncSessionList Sessions
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetSyncSessionsChangedNotification() { }

	public long get_ConnectionId() { }

	public NetSyncSessionList get_Sessions() { }

	public void set_ConnectionId(long value) { }

	public void set_Sessions(NetSyncSessionList value) { }

	public string ToJson() { }

}

