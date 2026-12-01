namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class MicrosoftMotionControllerProfile : OpenXRInteractionFeature
{
	public class HoloLensHand : XRController
	{
		private AxisControl <select>k__BackingField; //Field offset: 0x1A8
		private ButtonControl <selectPressed>k__BackingField; //Field offset: 0x1B0
		private AxisControl <squeeze>k__BackingField; //Field offset: 0x1B8
		private ButtonControl <squeezePressed>k__BackingField; //Field offset: 0x1C0
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1C8
		private PoseControl <pointer>k__BackingField; //Field offset: 0x1D0
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x1D8
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x1E0
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x1E8
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x1F0
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x1F8
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x200

		public PoseControl devicePose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector3Control devicePosition
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuaternionControl deviceRotation
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl isTracked
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PoseControl pointer
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector3Control pointerPosition
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuaternionControl pointerRotation
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl select
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl selectPressed
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl squeeze
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl squeezePressed
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public IntegerControl trackingState
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public HoloLensHand() { }

		protected override void FinishSetup() { }

		public PoseControl get_devicePose() { }

		public Vector3Control get_devicePosition() { }

		public QuaternionControl get_deviceRotation() { }

		public ButtonControl get_isTracked() { }

		public PoseControl get_pointer() { }

		public Vector3Control get_pointerPosition() { }

		public QuaternionControl get_pointerRotation() { }

		public AxisControl get_select() { }

		public ButtonControl get_selectPressed() { }

		public AxisControl get_squeeze() { }

		public ButtonControl get_squeezePressed() { }

		public IntegerControl get_trackingState() { }

		private void set_devicePose(PoseControl value) { }

		private void set_devicePosition(Vector3Control value) { }

		private void set_deviceRotation(QuaternionControl value) { }

		private void set_isTracked(ButtonControl value) { }

		private void set_pointer(PoseControl value) { }

		private void set_pointerPosition(Vector3Control value) { }

		private void set_pointerRotation(QuaternionControl value) { }

		private void set_select(AxisControl value) { }

		private void set_selectPressed(ButtonControl value) { }

		private void set_squeeze(AxisControl value) { }

		private void set_squeezePressed(ButtonControl value) { }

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

