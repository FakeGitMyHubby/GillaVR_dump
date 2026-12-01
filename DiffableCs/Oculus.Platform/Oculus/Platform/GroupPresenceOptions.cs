namespace Oculus.Platform;

public class GroupPresenceOptions
{
	public string DeeplinkMessageOverride; //Field offset: 0x10
	public string DestinationApiName; //Field offset: 0x18
	public bool IsJoinable; //Field offset: 0x20
	public string LobbySessionId; //Field offset: 0x28
	public string MatchSessionId; //Field offset: 0x30

	public GroupPresenceOptions() { }

	protected override void Finalize() { }

	public void SetDeeplinkMessageOverride(string value) { }

	public void SetDestinationApiName(string value) { }

	public void SetIsJoinable(bool value) { }

	public void SetLobbySessionId(string value) { }

	public void SetMatchSessionId(string value) { }

	public string ToJson() { }

}

