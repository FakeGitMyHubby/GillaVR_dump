namespace Oculus.Platform.Models;

[Preserve]
public class Party
{
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private UserList <InvitedUsersOptional>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private User <LeaderOptional>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private UserList <UsersOptional>k__BackingField; //Field offset: 0x28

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

	[JsonProperty("leader")]
	[Preserve]
	public User LeaderOptional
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

	public Party() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public UserList get_InvitedUsersOptional() { }

	[CompilerGenerated]
	public User get_LeaderOptional() { }

	[CompilerGenerated]
	public UserList get_UsersOptional() { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	[CompilerGenerated]
	public void set_InvitedUsersOptional(UserList value) { }

	[CompilerGenerated]
	public void set_LeaderOptional(User value) { }

	[CompilerGenerated]
	public void set_UsersOptional(UserList value) { }

	public string ToJson() { }

}

