namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class HTCViveControllerProfile : OpenXRInteractionFeature
{
	public class ReverbG2Controller : XRControllerWithRumble
	{
		private ButtonControl <primaryButton>k__BackingField; //Field offset: 0x1A8
		private ButtonControl <secondaryButton>k__BackingField; //Field offset: 0x1B0
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1B8
		private AxisControl <grip>k__BackingField; //Field offset: 0x1C0
		private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1C8
		private AxisControl <trigger>k__BackingField; //Field offset: 0x1D0
		private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D8
		private Vector2Control <thumbstick>k__BackingField; //Field offset: 0x1E0
		private ButtonControl <thumbstickClicked>k__BackingField; //Field offset: 0x1E8
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1F0
		private PoseControl <pointer>k__BackingField; //Field offset: 0x1F8
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x200
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x208
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x210
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x218
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x220
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x228
		private HapticControl <haptic>k__BackingField; //Field offset: 0x230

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

		public AxisControl grip
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl gripPressed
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

		public ButtonControl primaryButton
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl secondaryButton
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector2Control thumbstick
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl thumbstickClicked
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public IntegerControl trackingState
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl trigger
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl triggerPressed
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ReverbG2Controller() { }

		protected override void FinishSetup() { }

		public PoseControl get_devicePose() { }

		public Vector3Control get_devicePosition() { }

		public QuaternionControl get_deviceRotation() { }

		public AxisControl get_grip() { }

		public ButtonControl get_gripPressed() { }

		public HapticControl get_haptic() { }

		public ButtonControl get_isTracked() { }

		public ButtonControl get_menu() { }

		public PoseControl get_pointer() { }

		public Vector3Control get_pointerPosition() { }

		public QuaternionControl get_pointerRotation() { }

		public ButtonControl get_primaryButton() { }

		public ButtonControl get_secondaryButton() { }

		public Vector2Control get_thumbstick() { }

		public ButtonControl get_thumbstickClicked() { }

		public IntegerControl get_trackingState() { }

		public AxisControl get_trigger() { }

		public ButtonControl get_triggerPressed() { }

		private void set_devicePose(PoseControl value) { }

		private void set_devicePosition(Vector3Control value) { }

		private void set_deviceRotation(QuaternionControl value) { }

		private void set_grip(AxisControl value) { }

		private void set_gripPressed(ButtonControl value) { }

		private void set_haptic(HapticControl value) { }

		private void set_isTracked(ButtonControl value) { }

		private void set_menu(ButtonControl value) { }

		private void set_pointer(PoseControl value) { }

		private void set_pointerPosition(Vector3Control value) { }

		private void set_pointerRotation(QuaternionControl value) { }

		private void set_primaryButton(ButtonControl value) { }

		private void set_secondaryButton(ButtonControl value) { }

		private void set_thumbstick(Vector2Control value) { }

		private void set_thumbstickClicked(ButtonControl value) { }

		private void set_trackingState(IntegerControl value) { }

		private void set_trigger(AxisControl value) { }

		private void set_triggerPressed(ButtonControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string system = null; //Field offset: 0x0
	public const string squeeze = null; //Field offset: 0x0
	public const string menu = null; //Field offset: 0x0
	public const string trigger = null; //Field offset: 0x0
	public const string triggerClick = null; //Field offset: 0x0
	public const string trackpad = null; //Field offset: 0x0
	public const string trackpadClick = null; //Field offset: 0x0
	public const string trackpadTouch = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public HTCViveControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

