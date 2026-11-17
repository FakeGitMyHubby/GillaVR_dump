namespace Photon.Realtime;

public struct MatchmakingArguments
{
	public AppSettings PhotonSettings; //Field offset: 0x0
	public int PlayerTtlInSeconds; //Field offset: 0x8
	public int EmptyRoomTtlInSeconds; //Field offset: 0xC
	public string RoomName; //Field offset: 0x10
	public int MaxPlayers; //Field offset: 0x18
	public bool CanOnlyJoin; //Field offset: 0x1C
	public AsyncConfig AsyncConfig; //Field offset: 0x20
	public RealtimeClient NetworkClient; //Field offset: 0x28
	public AuthenticationValues AuthValues; //Field offset: 0x30
	public string PluginName; //Field offset: 0x38
	public MatchmakingReconnectInformation ReconnectInformation; //Field offset: 0x40
	public PhotonHashtable CustomProperties; //Field offset: 0x48
	public string[] ExpectedUsers; //Field offset: 0x50
	public TypedLobby Lobby; //Field offset: 0x58
	public string[] CustomLobbyProperties; //Field offset: 0x60
	public string SqlLobbyFilter; //Field offset: 0x68
	public object Ticket; //Field offset: 0x70
	public MatchmakingMode RandomMatchingType; //Field offset: 0x78
	public RoomOptions CustomRoomOptions; //Field offset: 0x80
	public Nullable<bool> IsRoomVisible; //Field offset: 0x88
	public Nullable<bool> IsRoomOpen; //Field offset: 0x8A
	public bool EnableCrc; //Field offset: 0x8C
	public bool FastReconnectDisabled; //Field offset: 0x8D

	public bool CanRejoin
	{
		 get { } //Length: 16
	}

	public string[] Plugins
	{
		 get { } //Length: 156
	}

	public string UserId
	{
		 get { } //Length: 24
		 set { } //Length: 140
	}

	private static void Assert(bool expected, string message) { }

	public bool get_CanRejoin() { }

	public string[] get_Plugins() { }

	public string get_UserId() { }

	public void set_UserId(string value) { }

	public override string ToString() { }

	public void Validate() { }

}

