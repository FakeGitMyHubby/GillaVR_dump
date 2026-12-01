namespace Oculus.Platform;

public class ApplicationOptions
{
	public string DeeplinkMessage; //Field offset: 0x10
	public string DestinationApiName; //Field offset: 0x18
	public string LobbySessionId; //Field offset: 0x20
	public string MatchSessionId; //Field offset: 0x28
	public ulong RoomId; //Field offset: 0x30

	public ApplicationOptions() { }

	protected override void Finalize() { }

	public void SetDeeplinkMessage(string value) { }

	public void SetDestinationApiName(string value) { }

	public void SetLobbySessionId(string value) { }

	public void SetMatchSessionId(string value) { }

	public void SetRoomId(ulong value) { }

	public string ToJson() { }

}

