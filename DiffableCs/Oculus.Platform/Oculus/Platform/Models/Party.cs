namespace Oculus.Platform.Models;

public class Party
{
	private ulong <ID>k__BackingField; //Field offset: 0x10
	private UserList <InvitedUsersOptional>k__BackingField; //Field offset: 0x18
	private User <LeaderOptional>k__BackingField; //Field offset: 0x20
	private UserList <UsersOptional>k__BackingField; //Field offset: 0x28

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

	public User LeaderOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UserList UsersOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Party() { }

	public ulong get_ID() { }

	public UserList get_InvitedUsersOptional() { }

	public User get_LeaderOptional() { }

	public UserList get_UsersOptional() { }

	public void set_ID(ulong value) { }

	public void set_InvitedUsersOptional(UserList value) { }

	public void set_LeaderOptional(User value) { }

	public void set_UsersOptional(UserList value) { }

	public string ToJson() { }

}

