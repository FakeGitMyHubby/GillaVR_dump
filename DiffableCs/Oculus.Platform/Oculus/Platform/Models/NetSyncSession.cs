namespace Oculus.Platform.Models;

public class NetSyncSession
{
	private long <ConnectionId>k__BackingField; //Field offset: 0x10
	private bool <Muted>k__BackingField; //Field offset: 0x18
	private ulong <SessionId>k__BackingField; //Field offset: 0x20
	private ulong <UserId>k__BackingField; //Field offset: 0x28
	private string <VoipGroup>k__BackingField; //Field offset: 0x30

	public long ConnectionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Muted
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong SessionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong UserId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string VoipGroup
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetSyncSession() { }

	public long get_ConnectionId() { }

	public bool get_Muted() { }

	public ulong get_SessionId() { }

	public ulong get_UserId() { }

	public string get_VoipGroup() { }

	public void set_ConnectionId(long value) { }

	public void set_Muted(bool value) { }

	public void set_SessionId(ulong value) { }

	public void set_UserId(ulong value) { }

	public void set_VoipGroup(string value) { }

	public string ToJson() { }

}

