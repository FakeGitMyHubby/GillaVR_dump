namespace Photon.Realtime;

public class EnterRoomArgs
{
	public string RoomName; //Field offset: 0x10
	public RoomOptions RoomOptions; //Field offset: 0x18
	public TypedLobby Lobby; //Field offset: 0x20
	public string[] ExpectedUsers; //Field offset: 0x28
	public object Ticket; //Field offset: 0x30
	protected internal bool OnGameServer; //Field offset: 0x38
	protected internal JoinMode JoinMode; //Field offset: 0x39

	public EnterRoomArgs() { }

	internal static EnterRoomArgs ShallowCopyToNewArgs(EnterRoomArgs o) { }

}

