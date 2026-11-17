namespace Oculus.Platform.Models;

[Preserve]
public class LaunchBlockFlowResult
{
	[CompilerGenerated]
	private bool <DidBlock>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <DidCancel>k__BackingField; //Field offset: 0x11

	[JsonProperty("did_block")]
	[Preserve]
	public bool DidBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("did_cancel")]
	[Preserve]
	public bool DidCancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LaunchBlockFlowResult() { }

	[CompilerGenerated]
	public bool get_DidBlock() { }

	[CompilerGenerated]
	public bool get_DidCancel() { }

	[CompilerGenerated]
	public void set_DidBlock(bool value) { }

	[CompilerGenerated]
	public void set_DidCancel(bool value) { }

	public string ToJson() { }

}

