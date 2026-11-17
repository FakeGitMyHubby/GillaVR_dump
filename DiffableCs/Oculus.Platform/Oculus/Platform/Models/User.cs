namespace Oculus.Platform.Models;

[Preserve]
public class User
{
	[CompilerGenerated]
	private string <DisplayName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <ImageURL>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ManagedInfo <ManagedInfoOptional>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <OculusID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Presence>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <PresenceDeeplinkMessage>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <PresenceDestinationApiName>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <PresenceLobbySessionId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <PresenceMatchSessionId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private UserPresenceStatus <PresenceStatus>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <SmallImageUrl>k__BackingField; //Field offset: 0x68

	[JsonProperty("display_name")]
	[Preserve]
	public string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("id")]
	[Preserve]
	public ulong ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("profile_url")]
	[Preserve]
	public string ImageURL
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("managed_info")]
	[Preserve]
	public ManagedInfo ManagedInfoOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("alias")]
	[Preserve]
	public string OculusID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("presence")]
	[Preserve]
	public string Presence
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("presence_deeplink_message")]
	[Preserve]
	public string PresenceDeeplinkMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("presence_destination_api_name")]
	[Preserve]
	public string PresenceDestinationApiName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("presence_lobby_session_id")]
	[Preserve]
	public string PresenceLobbySessionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("presence_match_session_id")]
	[Preserve]
	public string PresenceMatchSessionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("presence_status")]
	[Preserve]
	public UserPresenceStatus PresenceStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("profile_url_small")]
	[Preserve]
	public string SmallImageUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public User() { }

	[CompilerGenerated]
	public string get_DisplayName() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public string get_ImageURL() { }

	[CompilerGenerated]
	public ManagedInfo get_ManagedInfoOptional() { }

	[CompilerGenerated]
	public string get_OculusID() { }

	[CompilerGenerated]
	public string get_Presence() { }

	[CompilerGenerated]
	public string get_PresenceDeeplinkMessage() { }

	[CompilerGenerated]
	public string get_PresenceDestinationApiName() { }

	[CompilerGenerated]
	public string get_PresenceLobbySessionId() { }

	[CompilerGenerated]
	public string get_PresenceMatchSessionId() { }

	[CompilerGenerated]
	public UserPresenceStatus get_PresenceStatus() { }

	[CompilerGenerated]
	public string get_SmallImageUrl() { }

	[CompilerGenerated]
	public void set_DisplayName(string value) { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	[CompilerGenerated]
	public void set_ImageURL(string value) { }

	[CompilerGenerated]
	public void set_ManagedInfoOptional(ManagedInfo value) { }

	[CompilerGenerated]
	public void set_OculusID(string value) { }

	[CompilerGenerated]
	public void set_Presence(string value) { }

	[CompilerGenerated]
	public void set_PresenceDeeplinkMessage(string value) { }

	[CompilerGenerated]
	public void set_PresenceDestinationApiName(string value) { }

	[CompilerGenerated]
	public void set_PresenceLobbySessionId(string value) { }

	[CompilerGenerated]
	public void set_PresenceMatchSessionId(string value) { }

	[CompilerGenerated]
	public void set_PresenceStatus(UserPresenceStatus value) { }

	[CompilerGenerated]
	public void set_SmallImageUrl(string value) { }

	public string ToJson() { }

}

