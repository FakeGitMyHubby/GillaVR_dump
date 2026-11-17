namespace Oculus.Platform.Models;

[Preserve]
public class LaunchFriendRequestFlowResult
{
	[CompilerGenerated]
	private bool <DidCancel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <DidSendRequest>k__BackingField; //Field offset: 0x11

	[JsonProperty("did_cancel")]
	[Preserve]
	public bool DidCancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("did_send_request")]
	[Preserve]
	public bool DidSendRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LaunchFriendRequestFlowResult() { }

	[CompilerGenerated]
	public bool get_DidCancel() { }

	[CompilerGenerated]
	public bool get_DidSendRequest() { }

	[CompilerGenerated]
	public void set_DidCancel(bool value) { }

	[CompilerGenerated]
	public void set_DidSendRequest(bool value) { }

	public string ToJson() { }

}

