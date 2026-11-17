namespace Oculus.Platform.Models;

[Preserve]
public class SendInvitesResult
{
	[CompilerGenerated]
	private ApplicationInviteList <Invites>k__BackingField; //Field offset: 0x10

	[JsonProperty("invites")]
	[Preserve]
	public ApplicationInviteList Invites
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SendInvitesResult() { }

	[CompilerGenerated]
	public ApplicationInviteList get_Invites() { }

	[CompilerGenerated]
	public void set_Invites(ApplicationInviteList value) { }

	public string ToJson() { }

}

