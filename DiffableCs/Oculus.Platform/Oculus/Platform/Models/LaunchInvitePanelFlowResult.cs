namespace Oculus.Platform.Models;

[Preserve]
public class LaunchInvitePanelFlowResult
{
	[CompilerGenerated]
	private UserList <InvitedUsers>k__BackingField; //Field offset: 0x10

	[JsonProperty("invited_users")]
	[Preserve]
	public UserList InvitedUsers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LaunchInvitePanelFlowResult() { }

	[CompilerGenerated]
	public UserList get_InvitedUsers() { }

	[CompilerGenerated]
	public void set_InvitedUsers(UserList value) { }

	public string ToJson() { }

}

