namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class EyeGazeInteraction : OpenXRInteractionFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DeviceConfig, bool> <>9__32_0; //Field offset: 0x8
		public static Func<ActionBinding, bool> <>9__32_1; //Field offset: 0x10
		public static Func<ActionBinding, bool> <>9__32_2; //Field offset: 0x18
		public static Func<ActionConfig, bool> <>9__32_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <AddAdditiveActions>b__32_0(DeviceConfig d) { }

		internal bool <AddAdditiveActions>b__32_1(ActionBinding b) { }

		internal bool <AddAdditiveActions>b__32_2(ActionBinding b) { }

		internal bool <AddAdditiveActions>b__32_3(ActionConfig a) { }

	}

	public const string featureId = null; //Field offset: 0x0
	private const string userPath = null; //Field offset: 0x0
	private const string profile = null; //Field offset: 0x0
	private const string pose = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0
	public const string extensionString = null; //Field offset: 0x0
	private const string layoutName = null; //Field offset: 0x0

	public EyeGazeInteraction() { }

	protected override string GetDeviceLayoutName() { }

	protected override InteractionProfileType GetInteractionProfileType() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

