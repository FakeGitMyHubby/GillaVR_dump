namespace Oculus.Platform;

[Preserve]
public class GroupPresenceOptions
{
	[JsonProperty("deeplink_message_override")]
	[Preserve]
	public string DeeplinkMessageOverride; //Field offset: 0x10
	[JsonProperty("destination_api_name")]
	[Preserve]
	public string DestinationApiName; //Field offset: 0x18
	[JsonProperty("is_joinable")]
	[Preserve]
	public bool IsJoinable; //Field offset: 0x20
	[JsonProperty("lobby_session_id")]
	[Preserve]
	public string LobbySessionId; //Field offset: 0x28
	[JsonProperty("match_session_id")]
	[Preserve]
	public string MatchSessionId; //Field offset: 0x30

	[Preserve]
	public GroupPresenceOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetDeeplinkMessageOverride(string value) { }

	[Preserve]
	public void SetDestinationApiName(string value) { }

	[Preserve]
	public void SetIsJoinable(bool value) { }

	[Preserve]
	public void SetLobbySessionId(string value) { }

	[Preserve]
	public void SetMatchSessionId(string value) { }

	public string ToJson() { }

}

