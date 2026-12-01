namespace Photon.Realtime;

public class Room : RoomInfo
{
	private RealtimeClient <RealtimeClient>k__BackingField; //Field offset: 0x60
	private bool isOffline; //Field offset: 0x68
	private Dictionary<int, Player> players; //Field offset: 0x70
	private bool <BroadcastPropertiesChangeToAll>k__BackingField; //Field offset: 0x78
	private bool <SuppressRoomEvents>k__BackingField; //Field offset: 0x79
	private bool <SuppressPlayerInfo>k__BackingField; //Field offset: 0x7A
	private bool <PublishUserId>k__BackingField; //Field offset: 0x7B
	private bool <DeleteNullProperties>k__BackingField; //Field offset: 0x7C
	private TypedLobby <Lobby>k__BackingField; //Field offset: 0x80

	public bool AutoCleanUp
	{
		 get { } //Length: 8
	}

	public bool BroadcastPropertiesChangeToAll
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool DeleteNullProperties
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int EmptyRoomTtl
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public string[] ExpectedUsers
	{
		 get { } //Length: 8
	}

	public bool IsOffline
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool IsOpen
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public bool IsVisible
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public TypedLobby Lobby
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int MasterClientId
	{
		 get { } //Length: 8
		protected internal set { } //Length: 8
	}

	public int MaxPlayers
	{
		 get { } //Length: 8
		 set { } //Length: 264
	}

	public string Name
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int PlayerCount
	{
		 get { } //Length: 84
	}

	public Dictionary<int, Player> Players
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int PlayerTtl
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public object[] PropertiesListedInLobby
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool PublishUserId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RealtimeClient RealtimeClient
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool SuppressPlayerInfo
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool SuppressRoomEvents
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Room(string roomName, RoomOptions options, bool isOffline = null) { }

	public virtual bool AddPlayer(Player player) { }

	public bool ClearExpectedUsers() { }

	public bool get_AutoCleanUp() { }

	public bool get_BroadcastPropertiesChangeToAll() { }

	public bool get_DeleteNullProperties() { }

	public int get_EmptyRoomTtl() { }

	public string[] get_ExpectedUsers() { }

	public bool get_IsOffline() { }

	public bool get_IsOpen() { }

	public bool get_IsVisible() { }

	public TypedLobby get_Lobby() { }

	public int get_MasterClientId() { }

	public int get_MaxPlayers() { }

	public string get_Name() { }

	public int get_PlayerCount() { }

	public Dictionary<int, Player> get_Players() { }

	public int get_PlayerTtl() { }

	public object[] get_PropertiesListedInLobby() { }

	public bool get_PublishUserId() { }

	public RealtimeClient get_RealtimeClient() { }

	public bool get_SuppressPlayerInfo() { }

	public bool get_SuppressRoomEvents() { }

	public virtual Player GetPlayer(int id, bool findMaster = null) { }

	protected internal void InternalCacheProperties(PhotonHashtable propertiesToCache) { }

	internal void InternalCacheRoomFlags(int roomFlags) { }

	protected internal virtual void RemovePlayer(Player player) { }

	protected internal virtual void RemovePlayer(int id) { }

	private void set_BroadcastPropertiesChangeToAll(bool value) { }

	private void set_DeleteNullProperties(bool value) { }

	public void set_EmptyRoomTtl(int value) { }

	private void set_IsOffline(bool value) { }

	public void set_IsOpen(bool value) { }

	public void set_IsVisible(bool value) { }

	internal void set_Lobby(TypedLobby value) { }

	protected internal void set_MasterClientId(int value) { }

	public void set_MaxPlayers(int value) { }

	internal void set_Name(string value) { }

	private void set_Players(Dictionary<int, Player> value) { }

	public void set_PlayerTtl(int value) { }

	private void set_PropertiesListedInLobby(object[] value) { }

	private void set_PublishUserId(bool value) { }

	public void set_RealtimeClient(RealtimeClient value) { }

	private void set_SuppressPlayerInfo(bool value) { }

	private void set_SuppressRoomEvents(bool value) { }

	public virtual bool SetCustomProperties(PhotonHashtable propertiesToSet, PhotonHashtable expectedValues = null) { }

	public bool SetExpectedUsers(string[] newExpectedUsers) { }

	private bool SetExpectedUsers(string[] newExpectedUsers, string[] currentKnownExpectedUsers) { }

	public bool SetMasterClient(Player masterClientPlayer) { }

	public bool SetPropertiesListedInLobby(object[] lobbyProps) { }

	public virtual Player StorePlayer(Player player) { }

	public override string ToString() { }

	public string ToStringFull() { }

}

