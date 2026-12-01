namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class MetaQuestTouchPlusControllerProfile : OpenXRInteractionFeature
{
	public class KHRSimpleController : XRControllerWithRumble
	{
		private ButtonControl <select>k__BackingField; //Field offset: 0x1A8
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1B0
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1B8
		private PoseControl <pointer>k__BackingField; //Field offset: 0x1C0
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x1C8
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x1D0
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x1D8
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x1E0
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x1E8
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x1F0
		private HapticControl <haptic>k__BackingField; //Field offset: 0x1F8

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

		public HapticControl haptic
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl isTracked
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl menu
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

		public ButtonControl select
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public IntegerControl trackingState
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public KHRSimpleController() { }

		protected override void FinishSetup() { }

		public PoseControl get_devicePose() { }

		public Vector3Control get_devicePosition() { }

		public QuaternionControl get_deviceRotation() { }

		public HapticControl get_haptic() { }

		public ButtonControl get_isTracked() { }

		public ButtonControl get_menu() { }

		public PoseControl get_pointer() { }

		public Vector3Control get_pointerPosition() { }

		public QuaternionControl get_pointerRotation() { }

		public ButtonControl get_select() { }

		public IntegerControl get_trackingState() { }

		private void set_devicePose(PoseControl value) { }

		private void set_devicePosition(Vector3Control value) { }

		private void set_deviceRotation(QuaternionControl value) { }

		private void set_haptic(HapticControl value) { }

		private void set_isTracked(ButtonControl value) { }

		private void set_menu(ButtonControl value) { }

		private void set_pointer(PoseControl value) { }

		private void set_pointerPosition(Vector3Control value) { }

		private void set_pointerRotation(QuaternionControl value) { }

		private void set_select(ButtonControl value) { }

		private void set_trackingState(IntegerControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string triggerProximity = null; //Field offset: 0x0
	public const string triggerSlide = null; //Field offset: 0x0
	public const string triggerCurl = null; //Field offset: 0x0
	public const string triggerForce = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string thumbrest = null; //Field offset: 0x0
	public const string thumbstickTouch = null; //Field offset: 0x0
	public const string thumbstickClick = null; //Field offset: 0x0
	public const string thumbstick = null; //Field offset: 0x0
	public const string triggerTouch = null; //Field offset: 0x0
	public const string trigger = null; //Field offset: 0x0
	public const string squeeze = null; //Field offset: 0x0
	public const string system = null; //Field offset: 0x0
	public const string buttonBTouch = null; //Field offset: 0x0
	public const string buttonB = null; //Field offset: 0x0
	public const string buttonATouch = null; //Field offset: 0x0
	public const string buttonA = null; //Field offset: 0x0
	public const string menu = null; //Field offset: 0x0
	public const string buttonYTouch = null; //Field offset: 0x0
	public const string buttonY = null; //Field offset: 0x0
	public const string buttonXTouch = null; //Field offset: 0x0
	public const string buttonX = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string thumbProximity = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public MetaQuestTouchPlusControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

