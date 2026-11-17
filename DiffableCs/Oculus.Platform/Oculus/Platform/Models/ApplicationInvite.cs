namespace Oculus.Platform.Models;

[Preserve]
public class ApplicationInvite
{
	[CompilerGenerated]
	private Destination <DestinationOptional>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <LobbySessionId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <MatchSessionId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private User <RecipientOptional>k__BackingField; //Field offset: 0x38

	[JsonProperty("destination")]
	[Preserve]
	public Destination DestinationOptional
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

	[JsonProperty("is_active")]
	[Preserve]
	public bool IsActive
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

	[JsonProperty("recipient")]
	[Preserve]
	public User RecipientOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ApplicationInvite() { }

	[CompilerGenerated]
	public Destination get_DestinationOptional() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public bool get_IsActive() { }

	[CompilerGenerated]
	public string get_LobbySessionId() { }

	[CompilerGenerated]
	public string get_MatchSessionId() { }

	[CompilerGenerated]
	public User get_RecipientOptional() { }

	[CompilerGenerated]
	public void set_DestinationOptional(Destination value) { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	[CompilerGenerated]
	public void set_IsActive(bool value) { }

	[CompilerGenerated]
	public void set_LobbySessionId(string value) { }

	[CompilerGenerated]
	public void set_MatchSessionId(string value) { }

	[CompilerGenerated]
	public void set_RecipientOptional(User value) { }

	public string ToJson() { }

}

