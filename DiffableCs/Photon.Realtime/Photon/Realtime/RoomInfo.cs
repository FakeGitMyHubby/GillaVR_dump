namespace Photon.Realtime;

public class RoomInfo
{
	public bool RemovedFromList; //Field offset: 0x10
	private PhotonHashtable customProperties; //Field offset: 0x18
	protected int maxPlayers; //Field offset: 0x20
	protected int emptyRoomTtl; //Field offset: 0x24
	protected int playerTtl; //Field offset: 0x28
	protected string[] expectedUsers; //Field offset: 0x30
	protected bool isOpen; //Field offset: 0x38
	protected bool isVisible; //Field offset: 0x39
	protected bool autoCleanUp; //Field offset: 0x3A
	protected string name; //Field offset: 0x40
	protected int masterClientId; //Field offset: 0x48
	protected object[] propertiesListedInLobby; //Field offset: 0x50
	[CompilerGenerated]
	private int <PlayerCount>k__BackingField; //Field offset: 0x58

	public PhotonHashtable CustomProperties
	{
		 get { } //Length: 8
	}

	public bool IsOpen
	{
		 get { } //Length: 8
	}

	public bool IsVisible
	{
		 get { } //Length: 8
	}

	public int MaxPlayers
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public int PlayerCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected internal RoomInfo(string roomName, PhotonHashtable roomProperties) { }

	public override bool Equals(object other) { }

	public PhotonHashtable get_CustomProperties() { }

	public bool get_IsOpen() { }

	public bool get_IsVisible() { }

	public int get_MaxPlayers() { }

	public string get_Name() { }

	[CompilerGenerated]
	public int get_PlayerCount() { }

	public override int GetHashCode() { }

	protected internal void InternalCachePropertiesRoomInfo(PhotonHashtable propertiesToCache) { }

	[CompilerGenerated]
	private void set_PlayerCount(int value) { }

	public override string ToString() { }

	public string ToStringFull() { }

}

