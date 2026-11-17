namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class MicrosoftMotionControllerProfile : OpenXRInteractionFeature
{
	[InputControlLayout(displayName = "Hololens Hand (OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"})]
	[Preserve]
	public class HoloLensHand : XRController
	{
		[CompilerGenerated]
		private AxisControl <select>k__BackingField; //Field offset: 0x1A8
		[CompilerGenerated]
		private ButtonControl <selectPressed>k__BackingField; //Field offset: 0x1B0
		[CompilerGenerated]
		private AxisControl <squeeze>k__BackingField; //Field offset: 0x1B8
		[CompilerGenerated]
		private ButtonControl <squeezePressed>k__BackingField; //Field offset: 0x1C0
		[CompilerGenerated]
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1C8
		[CompilerGenerated]
		private PoseControl <pointer>k__BackingField; //Field offset: 0x1D0
		[CompilerGenerated]
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x1D8
		[CompilerGenerated]
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x1E0
		[CompilerGenerated]
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x1E8
		[CompilerGenerated]
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x1F0
		[CompilerGenerated]
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x1F8
		[CompilerGenerated]
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x200

		[InputControl(offset = 0, alias = "device", usage = "Device")]
		[Preserve]
		public PoseControl devicePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 20, alias = "gripPosition")]
		[Preserve]
		public Vector3Control devicePosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 32, alias = "gripOrientation")]
		[Preserve]
		public QuaternionControl deviceRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 132)]
		[Preserve]
		public ButtonControl isTracked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 0, usage = "Pointer")]
		[Preserve]
		public PoseControl pointer
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 80)]
		[Preserve]
		public Vector3Control pointerPosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 92, alias = "pointerOrientation")]
		[Preserve]
		public QuaternionControl pointerRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "PrimaryAxis")]
		[Preserve]
		public AxisControl select
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Primary", "selectbutton"}, usages = new IL2CPP_TYPE_STRING[] {"PrimaryButton"})]
		[Preserve]
		public ButtonControl selectPressed
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(alias = "Secondary", usage = "Grip")]
		[Preserve]
		public AxisControl squeeze
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"GripButton", "squeezeClicked"}, usages = new IL2CPP_TYPE_STRING[] {"GripButton"})]
		[Preserve]
		public ButtonControl squeezePressed
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 136)]
		[Preserve]
		public IntegerControl trackingState
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public HoloLensHand() { }

		protected override void FinishSetup() { }

		[CompilerGenerated]
		public PoseControl get_devicePose() { }

		[CompilerGenerated]
		public Vector3Control get_devicePosition() { }

		[CompilerGenerated]
		public QuaternionControl get_deviceRotation() { }

		[CompilerGenerated]
		public ButtonControl get_isTracked() { }

		[CompilerGenerated]
		public PoseControl get_pointer() { }

		[CompilerGenerated]
		public Vector3Control get_pointerPosition() { }

		[CompilerGenerated]
		public QuaternionControl get_pointerRotation() { }

		[CompilerGenerated]
		public AxisControl get_select() { }

		[CompilerGenerated]
		public ButtonControl get_selectPressed() { }

		[CompilerGenerated]
		public AxisControl get_squeeze() { }

		[CompilerGenerated]
		public ButtonControl get_squeezePressed() { }

		[CompilerGenerated]
		public IntegerControl get_trackingState() { }

		[CompilerGenerated]
		private void set_devicePose(PoseControl value) { }

		[CompilerGenerated]
		private void set_devicePosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_deviceRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_isTracked(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pointer(PoseControl value) { }

		[CompilerGenerated]
		private void set_pointerPosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_pointerRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_select(AxisControl value) { }

		[CompilerGenerated]
		private void set_selectPressed(ButtonControl value) { }

		[CompilerGenerated]
		private void set_squeeze(AxisControl value) { }

		[CompilerGenerated]
		private void set_squeezePressed(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackingState(IntegerControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string menu = null; //Field offset: 0x0
	public const string squeeze = null; //Field offset: 0x0
	public const string trigger = null; //Field offset: 0x0
	public const string thumbstick = null; //Field offset: 0x0
	public const string thumbstickClick = null; //Field offset: 0x0
	public const string trackpad = null; //Field offset: 0x0
	public const string trackpadClick = null; //Field offset: 0x0
	public const string trackpadTouch = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public MicrosoftMotionControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

