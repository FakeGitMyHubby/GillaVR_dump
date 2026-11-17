namespace Oculus.Platform.Models;

[Preserve]
public class GroupPresenceLeaveIntent
{
	[CompilerGenerated]
	private string <DestinationApiName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <LobbySessionId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <MatchSessionId>k__BackingField; //Field offset: 0x20

	[JsonProperty("destination_api_name")]
	[Preserve]
	public string DestinationApiName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("lobby_session_id")]
	[Preserve]
	public string LobbySessionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("match_session_id")]
	[Preserve]
	public string MatchSessionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public GroupPresenceLeaveIntent() { }

	[CompilerGenerated]
	public string get_DestinationApiName() { }

	[CompilerGenerated]
	public string get_LobbySessionId() { }

	[CompilerGenerated]
	public string get_MatchSessionId() { }

	[CompilerGenerated]
	public void set_DestinationApiName(string value) { }

	[CompilerGenerated]
	public void set_LobbySessionId(string value) { }

	[CompilerGenerated]
	public void set_MatchSessionId(string value) { }

	public string ToJson() { }

}

