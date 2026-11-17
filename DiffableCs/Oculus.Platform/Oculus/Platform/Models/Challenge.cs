namespace Oculus.Platform.Models;

[Preserve]
public class Challenge
{
	[CompilerGenerated]
	private ChallengeCreationType <CreationType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DateTime <EndDate>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private UserList <InvitedUsersOptional>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Leaderboard <Leaderboard>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private UserList <ParticipantsOptional>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DateTime <StartDate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <Title>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ChallengeVisibility <Visibility>k__BackingField; //Field offset: 0x58

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ChallengeCreationType>))]
	[JsonProperty("creation_type")]
	[Preserve]
	public ChallengeCreationType CreationType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("description")]
	[Preserve]
	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("end_date")]
	[Preserve]
	public DateTime EndDate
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

	[JsonProperty("invited_users")]
	[Preserve]
	public UserList InvitedUsersOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("leaderboard")]
	[Preserve]
	public Leaderboard Leaderboard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("participants")]
	[Preserve]
	public UserList ParticipantsOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("start_date")]
	[Preserve]
	public DateTime StartDate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("title")]
	[Preserve]
	public string Title
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ChallengeVisibility>))]
	[JsonProperty("visibility")]
	[Preserve]
	public ChallengeVisibility Visibility
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Challenge() { }

	[CompilerGenerated]
	public ChallengeCreationType get_CreationType() { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public DateTime get_EndDate() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public UserList get_InvitedUsersOptional() { }

	[CompilerGenerated]
	public Leaderboard get_Leaderboard() { }

	[CompilerGenerated]
	public UserList get_ParticipantsOptional() { }

	[CompilerGenerated]
	public DateTime get_StartDate() { }

	[CompilerGenerated]
	public string get_Title() { }

	[CompilerGenerated]
	public ChallengeVisibility get_Visibility() { }

	[CompilerGenerated]
	public void set_CreationType(ChallengeCreationType value) { }

	[CompilerGenerated]
	public void set_Description(string value) { }

	[CompilerGenerated]
	public void set_EndDate(DateTime value) { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	[CompilerGenerated]
	public void set_InvitedUsersOptional(UserList value) { }

	[CompilerGenerated]
	public void set_Leaderboard(Leaderboard value) { }

	[CompilerGenerated]
	public void set_ParticipantsOptional(UserList value) { }

	[CompilerGenerated]
	public void set_StartDate(DateTime value) { }

	[CompilerGenerated]
	public void set_Title(string value) { }

	[CompilerGenerated]
	public void set_Visibility(ChallengeVisibility value) { }

	public string ToJson() { }

}

