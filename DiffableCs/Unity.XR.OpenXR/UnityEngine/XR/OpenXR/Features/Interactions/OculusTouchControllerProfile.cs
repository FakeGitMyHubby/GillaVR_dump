namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class OculusTouchControllerProfile : OpenXRInteractionFeature
{
	[InputControlLayout(displayName = "Windows MR Controller (OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"})]
	[Preserve]
	public class WMRSpatialController : XRControllerWithRumble
	{
		[CompilerGenerated]
		private Vector2Control <joystick>k__BackingField; //Field offset: 0x1A8
		[CompilerGenerated]
		private Vector2Control <touchpad>k__BackingField; //Field offset: 0x1B0
		[CompilerGenerated]
		private AxisControl <grip>k__BackingField; //Field offset: 0x1B8
		[CompilerGenerated]
		private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1C0
		[CompilerGenerated]
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1C8
		[CompilerGenerated]
		private AxisControl <trigger>k__BackingField; //Field offset: 0x1D0
		[CompilerGenerated]
		private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D8
		[CompilerGenerated]
		private ButtonControl <joystickClicked>k__BackingField; //Field offset: 0x1E0
		[CompilerGenerated]
		private ButtonControl <touchpadClicked>k__BackingField; //Field offset: 0x1E8
		[CompilerGenerated]
		private ButtonControl <touchpadTouched>k__BackingField; //Field offset: 0x1F0
		[CompilerGenerated]
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1F8
		[CompilerGenerated]
		private PoseControl <pointer>k__BackingField; //Field offset: 0x200
		[CompilerGenerated]
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x208
		[CompilerGenerated]
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x210
		[CompilerGenerated]
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x218
		[CompilerGenerated]
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x220
		[CompilerGenerated]
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x228
		[CompilerGenerated]
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x230
		[CompilerGenerated]
		private HapticControl <haptic>k__BackingField; //Field offset: 0x238

		[InputControl(offset = 0, aliases = new IL2CPP_TYPE_STRING[] {"device", "gripPose"}, usage = "Device")]
		[Preserve]
		public PoseControl devicePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 40, aliases = new IL2CPP_TYPE_STRING[] {"gripPosition"})]
		[Preserve]
		public Vector3Control devicePosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 52, aliases = new IL2CPP_TYPE_STRING[] {"gripOrientation"})]
		[Preserve]
		public QuaternionControl deviceRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"GripAxis", "squeeze"}, usage = "Grip")]
		[Preserve]
		public AxisControl grip
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"GripButton", "squeezeClicked"}, usage = "GripButton")]
		[Preserve]
		public ButtonControl gripPressed
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "Haptic")]
		[Preserve]
		public HapticControl haptic
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 32)]
		[Preserve]
		public ButtonControl isTracked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Primary2DAxis", "thumbstickaxes", "thumbstick"}, usage = "Primary2DAxis")]
		[Preserve]
		public Vector2Control joystick
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"joystickClicked", "thumbstickpressed"}, usage = "Primary2DAxisClick")]
		[Preserve]
		public ButtonControl joystickClicked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Primary", "menubutton"}, usage = "MenuButton")]
		[Preserve]
		public ButtonControl menu
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 0, aliases = new IL2CPP_TYPE_STRING[] {"aimPose"}, usage = "Pointer")]
		[Preserve]
		public PoseControl pointer
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 100)]
		[Preserve]
		public Vector3Control pointerPosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 112, aliases = new IL2CPP_TYPE_STRING[] {"pointerOrientation"})]
		[Preserve]
		public QuaternionControl pointerRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Secondary2DAxis", "touchpadaxes", "trackpad"}, usage = "Secondary2DAxis")]
		[Preserve]
		public Vector2Control touchpad
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"joystickorpadpressed", "touchpadpressed", "trackpadClicked"}, usage = "Secondary2DAxisClick")]
		[Preserve]
		public ButtonControl touchpadClicked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"joystickorpadtouched", "touchpadtouched", "trackpadTouched"}, usage = "Secondary2DAxisTouch")]
		[Preserve]
		public ButtonControl touchpadTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 36)]
		[Preserve]
		public IntegerControl trackingState
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"triggeraxis"}, usage = "Trigger")]
		[Preserve]
		public AxisControl trigger
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(alias = "triggerbutton", usage = "TriggerButton")]
		[Preserve]
		public ButtonControl triggerPressed
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public WMRSpatialController() { }

		protected override void FinishSetup() { }

		[CompilerGenerated]
		public PoseControl get_devicePose() { }

		[CompilerGenerated]
		public Vector3Control get_devicePosition() { }

		[CompilerGenerated]
		public QuaternionControl get_deviceRotation() { }

		[CompilerGenerated]
		public AxisControl get_grip() { }

		[CompilerGenerated]
		public ButtonControl get_gripPressed() { }

		[CompilerGenerated]
		public HapticControl get_haptic() { }

		[CompilerGenerated]
		public ButtonControl get_isTracked() { }

		[CompilerGenerated]
		public Vector2Control get_joystick() { }

		[CompilerGenerated]
		public ButtonControl get_joystickClicked() { }

		[CompilerGenerated]
		public ButtonControl get_menu() { }

		[CompilerGenerated]
		public PoseControl get_pointer() { }

		[CompilerGenerated]
		public Vector3Control get_pointerPosition() { }

		[CompilerGenerated]
		public QuaternionControl get_pointerRotation() { }

		[CompilerGenerated]
		public Vector2Control get_touchpad() { }

		[CompilerGenerated]
		public ButtonControl get_touchpadClicked() { }

		[CompilerGenerated]
		public ButtonControl get_touchpadTouched() { }

		[CompilerGenerated]
		public IntegerControl get_trackingState() { }

		[CompilerGenerated]
		public AxisControl get_trigger() { }

		[CompilerGenerated]
		public ButtonControl get_triggerPressed() { }

		[CompilerGenerated]
		private void set_devicePose(PoseControl value) { }

		[CompilerGenerated]
		private void set_devicePosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_deviceRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_grip(AxisControl value) { }

		[CompilerGenerated]
		private void set_gripPressed(ButtonControl value) { }

		[CompilerGenerated]
		private void set_haptic(HapticControl value) { }

		[CompilerGenerated]
		private void set_isTracked(ButtonControl value) { }

		[CompilerGenerated]
		private void set_joystick(Vector2Control value) { }

		[CompilerGenerated]
		private void set_joystickClicked(ButtonControl value) { }

		[CompilerGenerated]
		private void set_menu(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pointer(PoseControl value) { }

		[CompilerGenerated]
		private void set_pointerPosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_pointerRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_touchpad(Vector2Control value) { }

		[CompilerGenerated]
		private void set_touchpadClicked(ButtonControl value) { }

		[CompilerGenerated]
		private void set_touchpadTouched(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackingState(IntegerControl value) { }

		[CompilerGenerated]
		private void set_trigger(AxisControl value) { }

		[CompilerGenerated]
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

