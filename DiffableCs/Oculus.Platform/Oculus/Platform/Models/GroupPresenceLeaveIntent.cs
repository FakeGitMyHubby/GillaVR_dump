namespace Oculus.Platform.Models;

public class GroupPresenceLeaveIntent
{
	private string <DestinationApiName>k__BackingField; //Field offset: 0x10
	private string <LobbySessionId>k__BackingField; //Field offset: 0x18
	private string <MatchSessionId>k__BackingField; //Field offset: 0x20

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

	public GroupPresenceLeaveIntent() { }

	public string get_DestinationApiName() { }

	public string get_LobbySessionId() { }

	public string get_MatchSessionId() { }

	public void set_DestinationApiName(string value) { }

	public void set_LobbySessionId(string value) { }

	public void set_MatchSessionId(string value) { }

	public string ToJson() { }

}

