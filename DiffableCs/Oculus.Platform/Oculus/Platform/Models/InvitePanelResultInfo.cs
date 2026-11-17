namespace Oculus.Platform.Models;

[Preserve]
public class InvitePanelResultInfo
{
	[CompilerGenerated]
	private bool <InvitesSent>k__BackingField; //Field offset: 0x10

	[JsonProperty("invites_sent")]
	[Preserve]
	public bool InvitesSent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public InvitePanelResultInfo() { }

	[CompilerGenerated]
	public bool get_InvitesSent() { }

	[CompilerGenerated]
	public void set_InvitesSent(bool value) { }

	public string ToJson() { }

}

