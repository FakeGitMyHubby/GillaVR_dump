namespace Photon.Realtime;

public class RoomOptions
{
	private bool isVisible; //Field offset: 0x10
	private bool isOpen; //Field offset: 0x11
	public int MaxPlayers; //Field offset: 0x14
	public int PlayerTtl; //Field offset: 0x18
	public int EmptyRoomTtl; //Field offset: 0x1C
	private bool cleanupCacheOnLeave; //Field offset: 0x20
	public PhotonHashtable CustomRoomProperties; //Field offset: 0x28
	public object[] CustomRoomPropertiesForLobby; //Field offset: 0x30
	public string[] Plugins; //Field offset: 0x38
	private bool <SuppressRoomEvents>k__BackingField; //Field offset: 0x40
	private bool <SuppressPlayerInfo>k__BackingField; //Field offset: 0x41
	private bool <PublishUserId>k__BackingField; //Field offset: 0x42
	private bool <DeleteNullProperties>k__BackingField; //Field offset: 0x43
	private bool broadcastPropsChangeToAll; //Field offset: 0x44

	public bool BroadcastPropsChangeToAll
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool CleanupCacheOnLeave
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool DeleteNullProperties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsOpen
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsVisible
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool PublishUserId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool SuppressPlayerInfo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool SuppressRoomEvents
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RoomOptions() { }

	public bool get_BroadcastPropsChangeToAll() { }

	public bool get_CleanupCacheOnLeave() { }

	public bool get_DeleteNullProperties() { }

	public bool get_IsOpen() { }

	public bool get_IsVisible() { }

	public bool get_PublishUserId() { }

	public bool get_SuppressPlayerInfo() { }

	public bool get_SuppressRoomEvents() { }

	public void set_BroadcastPropsChangeToAll(bool value) { }

	public void set_CleanupCacheOnLeave(bool value) { }

	public void set_DeleteNullProperties(bool value) { }

	public void set_IsOpen(bool value) { }

	public void set_IsVisible(bool value) { }

	public void set_PublishUserId(bool value) { }

	public void set_SuppressPlayerInfo(bool value) { }

	public void set_SuppressRoomEvents(bool value) { }

}

