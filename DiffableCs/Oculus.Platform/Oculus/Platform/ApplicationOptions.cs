namespace Oculus.Platform;

[Preserve]
public class ApplicationOptions
{
	[JsonProperty("deeplink_message")]
	[Preserve]
	public string DeeplinkMessage; //Field offset: 0x10
	[JsonProperty("destination_api_name")]
	[Preserve]
	public string DestinationApiName; //Field offset: 0x18
	[JsonProperty("lobby_session_id")]
	[Preserve]
	public string LobbySessionId; //Field offset: 0x20
	[JsonProperty("match_session_id")]
	[Preserve]
	public string MatchSessionId; //Field offset: 0x28
	[JsonProperty("room_id")]
	[Preserve]
	public ulong RoomId; //Field offset: 0x30

	[Preserve]
	public ApplicationOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetDeeplinkMessage(string value) { }

	[Preserve]
	public void SetDestinationApiName(string value) { }

	[Preserve]
	public void SetLobbySessionId(string value) { }

	[Preserve]
	public void SetMatchSessionId(string value) { }

	[Preserve]
	public void SetRoomId(ulong value) { }

	public string ToJson() { }

}

