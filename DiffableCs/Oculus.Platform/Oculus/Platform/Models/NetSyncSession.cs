namespace Oculus.Platform.Models;

[Preserve]
public class NetSyncSession
{
	[CompilerGenerated]
	private long <ConnectionId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Muted>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <SessionId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ulong <UserId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <VoipGroup>k__BackingField; //Field offset: 0x30

	[JsonProperty("connection_id")]
	[Preserve]
	public long ConnectionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("muted")]
	[Preserve]
	public bool Muted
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

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("user_id")]
	[Preserve]
	public ulong UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("voip_group")]
	[Preserve]
	public string VoipGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetSyncSession() { }

	[CompilerGenerated]
	public long get_ConnectionId() { }

	[CompilerGenerated]
	public bool get_Muted() { }

	[CompilerGenerated]
	public ulong get_SessionId() { }

	[CompilerGenerated]
	public ulong get_UserId() { }

	[CompilerGenerated]
	public string get_VoipGroup() { }

	[CompilerGenerated]
	public void set_ConnectionId(long value) { }

	[CompilerGenerated]
	public void set_Muted(bool value) { }

	[CompilerGenerated]
	public void set_SessionId(ulong value) { }

	[CompilerGenerated]
	public void set_UserId(ulong value) { }

	[CompilerGenerated]
	public void set_VoipGroup(string value) { }

	public string ToJson() { }

}

