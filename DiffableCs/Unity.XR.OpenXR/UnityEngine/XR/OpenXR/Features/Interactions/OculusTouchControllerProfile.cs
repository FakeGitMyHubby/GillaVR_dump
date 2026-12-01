namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class OculusTouchControllerProfile : OpenXRInteractionFeature
{
	public class WMRSpatialController : XRControllerWithRumble
	{
		private Vector2Control <joystick>k__BackingField; //Field offset: 0x1A8
		private Vector2Control <touchpad>k__BackingField; //Field offset: 0x1B0
		private AxisControl <grip>k__BackingField; //Field offset: 0x1B8
		private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1C0
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1C8
		private AxisControl <trigger>k__BackingField; //Field offset: 0x1D0
		private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D8
		private ButtonControl <joystickClicked>k__BackingField; //Field offset: 0x1E0
		private ButtonControl <touchpadClicked>k__BackingField; //Field offset: 0x1E8
		private ButtonControl <touchpadTouched>k__BackingField; //Field offset: 0x1F0
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1F8
		private PoseControl <pointer>k__BackingField; //Field offset: 0x200
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x208
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x210
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x218
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x220
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x228
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x230
		private HapticControl <haptic>k__BackingField; //Field offset: 0x238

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

		public Vector2Control joystick
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl joystickClicked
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

		public Vector2Control touchpad
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl touchpadClicked
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl touchpadTouched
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

		public WMRSpatialController() { }

		protected override void FinishSetup() { }

		public PoseControl get_devicePose() { }

		public Vector3Control get_devicePosition() { }

		public QuaternionControl get_deviceRotation() { }

		public AxisControl get_grip() { }

		public ButtonControl get_gripPressed() { }

		public HapticControl get_haptic() { }

		public ButtonControl get_isTracked() { }

		public Vector2Control get_joystick() { }

		public ButtonControl get_joystickClicked() { }

		public ButtonControl get_menu() { }

		public PoseControl get_pointer() { }

		public Vector3Control get_pointerPosition() { }

		public QuaternionControl get_pointerRotation() { }

		public Vector2Control get_touchpad() { }

		public ButtonControl get_touchpadClicked() { }

		public ButtonControl get_touchpadTouched() { }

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

		private void set_joystick(Vector2Control value) { }

		private void set_joystickClicked(ButtonControl value) { }

		private void set_menu(ButtonControl value) { }

		private void set_pointer(PoseControl value) { }

		private void set_pointerPosition(Vector3Control value) { }

		private void set_pointerRotation(QuaternionControl value) { }

		private void set_touchpad(Vector2Control value) { }

		private void set_touchpadClicked(ButtonControl value) { }

		private void set_touchpadTouched(ButtonControl value) { }

		private void set_trackingState(IntegerControl value) { }

		private void set_trigger(AxisControl value) { }

		private void set_triggerPressed(ButtonControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string thumbrest = null; //Field offset: 0x0
	public const string thumbstickTouch = null; //Field offset: 0x0
	public const string thumbstickClick = null; //Field offset: 0x0
	public const string thumbstick = null; //Field offset: 0x0
	public const string triggerTouch = null; //Field offset: 0x0
	public const string trigger = null; //Field offset: 0x0
	public const string squeeze = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	public const string system = null; //Field offset: 0x0
	public const string buttonB = null; //Field offset: 0x0
	public const string buttonATouch = null; //Field offset: 0x0
	public const string buttonA = null; //Field offset: 0x0
	public const string menu = null; //Field offset: 0x0
	public const string buttonYTouch = null; //Field offset: 0x0
	public const string buttonY = null; //Field offset: 0x0
	public const string buttonXTouch = null; //Field offset: 0x0
	public const string buttonX = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string buttonBTouch = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public OculusTouchControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

