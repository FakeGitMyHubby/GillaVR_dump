namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class HandInteractionProfile : OpenXRInteractionFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public ActionConfig additiveAction; //Field offset: 0x10
		public Func<ActionBinding, bool> <>9__3; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal bool <AddAdditiveActions>b__3(ActionBinding b) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string poke = null; //Field offset: 0x0
	public const string pinch = null; //Field offset: 0x0
	public const string pinchValue = null; //Field offset: 0x0
	public const string pinchReady = null; //Field offset: 0x0
	public const string pointerActivateValue = null; //Field offset: 0x0
	public const string pointerActivateReady = null; //Field offset: 0x0
	public const string graspValue = null; //Field offset: 0x0
	public const string graspReady = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0
	public const string extensionString = null; //Field offset: 0x0

	public HandInteractionProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

