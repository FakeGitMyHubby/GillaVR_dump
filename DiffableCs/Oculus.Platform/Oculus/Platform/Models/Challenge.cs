namespace Oculus.Platform.Models;

public class Challenge
{
	private ChallengeCreationType <CreationType>k__BackingField; //Field offset: 0x10
	private string <Description>k__BackingField; //Field offset: 0x18
	private DateTime <EndDate>k__BackingField; //Field offset: 0x20
	private ulong <ID>k__BackingField; //Field offset: 0x28
	private UserList <InvitedUsersOptional>k__BackingField; //Field offset: 0x30
	private Leaderboard <Leaderboard>k__BackingField; //Field offset: 0x38
	private UserList <ParticipantsOptional>k__BackingField; //Field offset: 0x40
	private DateTime <StartDate>k__BackingField; //Field offset: 0x48
	private string <Title>k__BackingField; //Field offset: 0x50
	private ChallengeVisibility <Visibility>k__BackingField; //Field offset: 0x58

	public ChallengeCreationType CreationType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Description
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime EndDate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UserList InvitedUsersOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Leaderboard Leaderboard
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UserList ParticipantsOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime StartDate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Title
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ChallengeVisibility Visibility
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Challenge() { }

	public ChallengeCreationType get_CreationType() { }

	public string get_Description() { }

	public DateTime get_EndDate() { }

	public ulong get_ID() { }

	public UserList get_InvitedUsersOptional() { }

	public Leaderboard get_Leaderboard() { }

	public UserList get_ParticipantsOptional() { }

	public DateTime get_StartDate() { }

	public string get_Title() { }

	public ChallengeVisibility get_Visibility() { }

	public void set_CreationType(ChallengeCreationType value) { }

	public void set_Description(string value) { }

	public void set_EndDate(DateTime value) { }

	public void set_ID(ulong value) { }

	public void set_InvitedUsersOptional(UserList value) { }

	public void set_Leaderboard(Leaderboard value) { }

	public void set_ParticipantsOptional(UserList value) { }

	public void set_StartDate(DateTime value) { }

	public void set_Title(string value) { }

	public void set_Visibility(ChallengeVisibility value) { }

	public string ToJson() { }

}

