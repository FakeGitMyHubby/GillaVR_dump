namespace Oculus.Platform.Models;

public class GroupPresenceJoinIntent
{
	private string <DeeplinkMessage>k__BackingField; //Field offset: 0x10
	private string <DestinationApiName>k__BackingField; //Field offset: 0x18
	private string <LobbySessionId>k__BackingField; //Field offset: 0x20
	private string <MatchSessionId>k__BackingField; //Field offset: 0x28

	public string DeeplinkMessage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string DestinationApiName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string LobbySessionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string MatchSessionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GroupPresenceJoinIntent() { }

	public string get_DeeplinkMessage() { }

	public string get_DestinationApiName() { }

	public string get_LobbySessionId() { }

	public string get_MatchSessionId() { }

	public void set_DeeplinkMessage(string value) { }

	public void set_DestinationApiName(string value) { }

	public void set_LobbySessionId(string value) { }

	public void set_MatchSessionId(string value) { }

	public string ToJson() { }

}

