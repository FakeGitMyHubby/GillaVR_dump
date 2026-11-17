namespace UnityEngine.XR.OpenXR.Input;

[InputControlLayout(displayName = "OpenXR HMD")]
[Preserve]
internal class OpenXRHmd : XRHMD
{
	[CompilerGenerated]
	private ButtonControl <userPresence>k__BackingField; //Field offset: 0x1D8

	[InputControl]
	[Preserve]
	private ButtonControl userPresence
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public OpenXRHmd() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	private ButtonControl get_userPresence() { }

	[CompilerGenerated]
	private void set_userPresence(ButtonControl value) { }

}

