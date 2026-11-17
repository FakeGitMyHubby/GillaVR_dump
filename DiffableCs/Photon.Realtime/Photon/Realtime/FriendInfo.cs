namespace Photon.Realtime;

public class FriendInfo
{
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsOnline>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Room>k__BackingField; //Field offset: 0x20

	public bool IsInRoom
	{
		 get { } //Length: 40
	}

	public bool IsOnline
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected internal set { } //Length: 8
	}

	public string Room
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected internal set { } //Length: 8
	}

	public string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected internal set { } //Length: 8
	}

	public FriendInfo() { }

	public bool get_IsInRoom() { }

	[CompilerGenerated]
	public bool get_IsOnline() { }

	[CompilerGenerated]
	public string get_Room() { }

	[CompilerGenerated]
	public string get_UserId() { }

	[CompilerGenerated]
	protected internal void set_IsOnline(bool value) { }

	[CompilerGenerated]
	protected internal void set_Room(string value) { }

	[CompilerGenerated]
	protected internal void set_UserId(string value) { }

	public override string ToString() { }

}

