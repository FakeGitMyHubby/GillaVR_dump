namespace Photon.Realtime;

public class FriendInfo
{
	private string <UserId>k__BackingField; //Field offset: 0x10
	private bool <IsOnline>k__BackingField; //Field offset: 0x18
	private string <Room>k__BackingField; //Field offset: 0x20

	public bool IsInRoom
	{
		 get { } //Length: 40
	}

	public bool IsOnline
	{
		 get { } //Length: 8
		protected internal set { } //Length: 8
	}

	public string Room
	{
		 get { } //Length: 8
		protected internal set { } //Length: 8
	}

	public string UserId
	{
		 get { } //Length: 8
		protected internal set { } //Length: 8
	}

	public FriendInfo() { }

	public bool get_IsInRoom() { }

	public bool get_IsOnline() { }

	public string get_Room() { }

	public string get_UserId() { }

	protected internal void set_IsOnline(bool value) { }

	protected internal void set_Room(string value) { }

	protected internal void set_UserId(string value) { }

	public override string ToString() { }

}

