namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class ValveIndexControllerProfile : OpenXRInteractionFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DeviceConfig, bool> <>9__15_0; //Field offset: 0x8
		public static Func<ActionConfig, bool> <>9__15_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <AddAdditiveActions>b__15_0(DeviceConfig d) { }

		internal bool <AddAdditiveActions>b__15_1(ActionConfig a) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string trackpadTouch = null; //Field offset: 0x0
	public const string trackpadForce = null; //Field offset: 0x0
	public const string trackpad = null; //Field offset: 0x0
	public const string thumbstickTouch = null; //Field offset: 0x0
	public const string thumbstickClick = null; //Field offset: 0x0
	public const string thumbstick = null; //Field offset: 0x0
	public const string triggerTouch = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	public const string trigger = null; //Field offset: 0x0
	public const string squeezeForce = null; //Field offset: 0x0
	public const string squeeze = null; //Field offset: 0x0
	public const string buttonBTouch = null; //Field offset: 0x0
	public const string buttonB = null; //Field offset: 0x0
	public const string buttonATouch = null; //Field offset: 0x0
	public const string buttonA = null; //Field offset: 0x0
	public const string systemTouch = null; //Field offset: 0x0
	public const string system = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string triggerClick = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public ValveIndexControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

