namespace Oculus.Platform.Models;

[Preserve]
public class NetSyncConnection
{
	[CompilerGenerated]
	private long <ConnectionId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private NetSyncDisconnectReason <DisconnectReason>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <SessionId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private NetSyncConnectionStatus <Status>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <ZoneId>k__BackingField; //Field offset: 0x30

	[JsonProperty("connection_id")]
	[Preserve]
	public long ConnectionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("disconnect_reason")]
	[Preserve]
	public NetSyncDisconnectReason DisconnectReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("session_id")]
	[Preserve]
	public ulong SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.NetSyncConnectionStatus>))]
	[JsonProperty("status")]
	[Preserve]
	public NetSyncConnectionStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("zone_id")]
	[Preserve]
	public string ZoneId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetSyncConnection() { }

	[CompilerGenerated]
	public long get_ConnectionId() { }

	[CompilerGenerated]
	public NetSyncDisconnectReason get_DisconnectReason() { }

	[CompilerGenerated]
	public ulong get_SessionId() { }

	[CompilerGenerated]
	public NetSyncConnectionStatus get_Status() { }

	[CompilerGenerated]
	public string get_ZoneId() { }

	[CompilerGenerated]
	public void set_ConnectionId(long value) { }

	[CompilerGenerated]
	public void set_DisconnectReason(NetSyncDisconnectReason value) { }

	[CompilerGenerated]
	public void set_SessionId(ulong value) { }

	[CompilerGenerated]
	public void set_Status(NetSyncConnectionStatus value) { }

	[CompilerGenerated]
	public void set_ZoneId(string value) { }

	public string ToJson() { }

}

