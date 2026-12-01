namespace Oculus.Platform.Models;

public class LaunchDetails
{
	private string <DeeplinkMessage>k__BackingField; //Field offset: 0x10
	private string <DestinationApiName>k__BackingField; //Field offset: 0x18
	private string <LaunchSource>k__BackingField; //Field offset: 0x20
	private LaunchType <LaunchType>k__BackingField; //Field offset: 0x28
	private string <LobbySessionID>k__BackingField; //Field offset: 0x30
	private string <MatchSessionID>k__BackingField; //Field offset: 0x38
	private string <TrackingID>k__BackingField; //Field offset: 0x40
	private UserList <UsersOptional>k__BackingField; //Field offset: 0x48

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

	public string LaunchSource
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LaunchType LaunchType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string LobbySessionID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string MatchSessionID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string TrackingID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UserList UsersOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LaunchDetails() { }

	public string get_DeeplinkMessage() { }

	public string get_DestinationApiName() { }

	public string get_LaunchSource() { }

	public LaunchType get_LaunchType() { }

	public string get_LobbySessionID() { }

	public string get_MatchSessionID() { }

	public string get_TrackingID() { }

	public UserList get_UsersOptional() { }

	public void set_DeeplinkMessage(string value) { }

	public void set_DestinationApiName(string value) { }

	public void set_LaunchSource(string value) { }

	public void set_LaunchType(LaunchType value) { }

	public void set_LobbySessionID(string value) { }

	public void set_MatchSessionID(string value) { }

	public void set_TrackingID(string value) { }

	public void set_UsersOptional(UserList value) { }

	public string ToJson() { }

}

