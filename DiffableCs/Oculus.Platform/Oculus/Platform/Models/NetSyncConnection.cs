namespace Oculus.Platform.Models;

public class NetSyncConnection
{
	private long <ConnectionId>k__BackingField; //Field offset: 0x10
	private NetSyncDisconnectReason <DisconnectReason>k__BackingField; //Field offset: 0x18
	private ulong <SessionId>k__BackingField; //Field offset: 0x20
	private NetSyncConnectionStatus <Status>k__BackingField; //Field offset: 0x28
	private string <ZoneId>k__BackingField; //Field offset: 0x30

	public long ConnectionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetSyncDisconnectReason DisconnectReason
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong SessionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetSyncConnectionStatus Status
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ZoneId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetSyncConnection() { }

	public long get_ConnectionId() { }

	public NetSyncDisconnectReason get_DisconnectReason() { }

	public ulong get_SessionId() { }

	public NetSyncConnectionStatus get_Status() { }

	public string get_ZoneId() { }

	public void set_ConnectionId(long value) { }

	public void set_DisconnectReason(NetSyncDisconnectReason value) { }

	public void set_SessionId(ulong value) { }

	public void set_Status(NetSyncConnectionStatus value) { }

	public void set_ZoneId(string value) { }

	public string ToJson() { }

}

