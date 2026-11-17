namespace Photon.Realtime;

public class JoinRandomRoomArgs
{
	public PhotonHashtable ExpectedCustomRoomProperties; //Field offset: 0x10
	public int ExpectedMaxPlayers; //Field offset: 0x18
	public MatchmakingMode MatchingType; //Field offset: 0x1C
	public TypedLobby Lobby; //Field offset: 0x20
	public string SqlLobbyFilter; //Field offset: 0x28
	public string[] ExpectedUsers; //Field offset: 0x30
	public object Ticket; //Field offset: 0x38

	public JoinRandomRoomArgs() { }

}

