namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class HPReverbG2ControllerProfile : OpenXRInteractionFeature
{
	[InputControlLayout(displayName = "Eye Gaze (OpenXR)", isGenericTypeOfDevice = True)]
	[Preserve]
	public class EyeGazeDevice : OpenXRDevice
	{
		[CompilerGenerated]
		private PoseControl <pose>k__BackingField; //Field offset: 0x188

		[InputControl(offset = 0, usages = new IL2CPP_TYPE_STRING[] {"Device", "gaze"})]
		[Preserve]
		public PoseControl pose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public EyeGazeDevice() { }

		protected override void FinishSetup() { }

		[CompilerGenerated]
		public PoseControl get_pose() { }

		[CompilerGenerated]
		private void set_pose(PoseControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string buttonX = null; //Field offset: 0x0
	public const string buttonY = null; //Field offset: 0x0
	public const string buttonA = null; //Field offset: 0x0
	public const string buttonB = null; //Field offset: 0x0
	public const string menu = null; //Field offset: 0x0
	public const string squeeze = null; //Field offset: 0x0
	public const string trigger = null; //Field offset: 0x0
	public const string thumbstick = null; //Field offset: 0x0
	public const string thumbstickClick = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public HPReverbG2ControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

