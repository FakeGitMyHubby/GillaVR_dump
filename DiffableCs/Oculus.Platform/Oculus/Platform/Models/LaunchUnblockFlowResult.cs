namespace Oculus.Platform.Models;

[Preserve]
public class LaunchUnblockFlowResult
{
	[CompilerGenerated]
	private bool <DidCancel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <DidUnblock>k__BackingField; //Field offset: 0x11

	[JsonProperty("did_cancel")]
	[Preserve]
	public bool DidCancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("did_unblock")]
	[Preserve]
	public bool DidUnblock
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LaunchUnblockFlowResult() { }

	[CompilerGenerated]
	public bool get_DidCancel() { }

	[CompilerGenerated]
	public bool get_DidUnblock() { }

	[CompilerGenerated]
	public void set_DidCancel(bool value) { }

	[CompilerGenerated]
	public void set_DidUnblock(bool value) { }

	public string ToJson() { }

}

