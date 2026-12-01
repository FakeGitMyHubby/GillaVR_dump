namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class HPReverbG2ControllerProfile : OpenXRInteractionFeature
{
	public class EyeGazeDevice : OpenXRDevice
	{
		private PoseControl <pose>k__BackingField; //Field offset: 0x188

		public PoseControl pose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public EyeGazeDevice() { }

		protected override void FinishSetup() { }

		public PoseControl get_pose() { }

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

