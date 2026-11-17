namespace Oculus.Platform.Models;

[Preserve]
public class LaunchDetails
{
	[CompilerGenerated]
	private string <DeeplinkMessage>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <DestinationApiName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <LaunchSource>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private LaunchType <LaunchType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <LobbySessionID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <MatchSessionID>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <TrackingID>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private UserList <UsersOptional>k__BackingField; //Field offset: 0x48

	[JsonProperty("deeplink_message")]
	[Preserve]
	public string DeeplinkMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("destination_api_name")]
	[Preserve]
	public string DestinationApiName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("launch_source")]
	[Preserve]
	public string LaunchSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.LaunchType>))]
	[JsonProperty("type")]
	[Preserve]
	public LaunchType LaunchType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("lobby_session_id")]
	[Preserve]
	public string LobbySessionID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("match_session_id")]
	[Preserve]
	public string MatchSessionID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("tracking_id")]
	[Preserve]
	public string TrackingID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("users")]
	[Preserve]
	public UserList UsersOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LaunchDetails() { }

	[CompilerGenerated]
	public string get_DeeplinkMessage() { }

	[CompilerGenerated]
	public string get_DestinationApiName() { }

	[CompilerGenerated]
	public string get_LaunchSource() { }

	[CompilerGenerated]
	public LaunchType get_LaunchType() { }

	[CompilerGenerated]
	public string get_LobbySessionID() { }

	[CompilerGenerated]
	public string get_MatchSessionID() { }

	[CompilerGenerated]
	public string get_TrackingID() { }

	[CompilerGenerated]
	public UserList get_UsersOptional() { }

	[CompilerGenerated]
	public void set_DeeplinkMessage(string value) { }

	[CompilerGenerated]
	public void set_DestinationApiName(string value) { }

	[CompilerGenerated]
	public void set_LaunchSource(string value) { }

	[CompilerGenerated]
	public void set_LaunchType(LaunchType value) { }

	[CompilerGenerated]
	public void set_LobbySessionID(string value) { }

	[CompilerGenerated]
	public void set_MatchSessionID(string value) { }

	[CompilerGenerated]
	public void set_TrackingID(string value) { }

	[CompilerGenerated]
	public void set_UsersOptional(UserList value) { }

	public string ToJson() { }

}

