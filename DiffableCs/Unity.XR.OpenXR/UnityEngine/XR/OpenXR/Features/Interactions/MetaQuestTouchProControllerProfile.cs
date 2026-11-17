namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class MetaQuestTouchProControllerProfile : OpenXRInteractionFeature
{
	[InputControlLayout(displayName = "Meta Quest Touch Plus Controller(OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"})]
	[Preserve]
	public class QuestTouchPlusController : XRControllerWithRumble
	{
		[CompilerGenerated]
		private Vector2Control <thumbstick>k__BackingField; //Field offset: 0x1A8
		[CompilerGenerated]
		private AxisControl <grip>k__BackingField; //Field offset: 0x1B0
		[CompilerGenerated]
		private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1B8
		[CompilerGenerated]
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1C0
		[CompilerGenerated]
		private ButtonControl <primaryButton>k__BackingField; //Field offset: 0x1C8
		[CompilerGenerated]
		private ButtonControl <primaryTouched>k__BackingField; //Field offset: 0x1D0
		[CompilerGenerated]
		private ButtonControl <secondaryButton>k__BackingField; //Field offset: 0x1D8
		[CompilerGenerated]
		private ButtonControl <secondaryTouched>k__BackingField; //Field offset: 0x1E0
		[CompilerGenerated]
		private AxisControl <trigger>k__BackingField; //Field offset: 0x1E8
		[CompilerGenerated]
		private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1F0
		[CompilerGenerated]
		private ButtonControl <triggerTouched>k__BackingField; //Field offset: 0x1F8
		[CompilerGenerated]
		private ButtonControl <thumbstickClicked>k__BackingField; //Field offset: 0x200
		[CompilerGenerated]
		private ButtonControl <thumbstickTouched>k__BackingField; //Field offset: 0x208
		[CompilerGenerated]
		private ButtonControl <thumbrestTouched>k__BackingField; //Field offset: 0x210
		[CompilerGenerated]
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x218
		[CompilerGenerated]
		private PoseControl <pointer>k__BackingField; //Field offset: 0x220
		[CompilerGenerated]
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x228
		[CompilerGenerated]
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x230
		[CompilerGenerated]
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x238
		[CompilerGenerated]
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x240
		[CompilerGenerated]
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x248
		[CompilerGenerated]
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x250
		[CompilerGenerated]
		private HapticControl <haptic>k__BackingField; //Field offset: 0x258
		[CompilerGenerated]
		private AxisControl <triggerForce>k__BackingField; //Field offset: 0x260
		[CompilerGenerated]
		private AxisControl <triggerCurl>k__BackingField; //Field offset: 0x268
		[CompilerGenerated]
		private AxisControl <triggerSlide>k__BackingField; //Field offset: 0x270
		[CompilerGenerated]
		private ButtonControl <triggerProximity>k__BackingField; //Field offset: 0x278
		[CompilerGenerated]
		private ButtonControl <thumbProximity>k__BackingField; //Field offset: 0x280

		[InputControl(offset = 0, aliases = new IL2CPP_TYPE_STRING[] {"device", "gripPose"}, usage = "Device")]
		[Preserve]
		public PoseControl devicePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 36, noisy = True, alias = "gripPosition")]
		[Preserve]
		public Vector3Control devicePosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 48, noisy = True, alias = "gripOrientation")]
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

		[InputControl(offset = 28, usage = "IsTracked")]
		[Preserve]
		public ButtonControl isTracked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Primary", "menuButton", "systemButton"}, usage = "MenuButton")]
		[Preserve]
		public ButtonControl menu
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 0, alias = "aimPose", usage = "Pointer")]
		[Preserve]
		public PoseControl pointer
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 96)]
		[Preserve]
		public Vector3Control pointerPosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 108, alias = "pointerOrientation")]
		[Preserve]
		public QuaternionControl pointerRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"A", "X", "buttonA", "buttonX"}, usage = "PrimaryButton")]
		[Preserve]
		public ButtonControl primaryButton
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"ATouched", "XTouched", "ATouch", "XTouch", "buttonATouched", "buttonXTouched"}, usage = "PrimaryTouch")]
		[Preserve]
		public ButtonControl primaryTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"B", "Y", "buttonB", "buttonY"}, usage = "SecondaryButton")]
		[Preserve]
		public ButtonControl secondaryButton
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"BTouched", "YTouched", "BTouch", "YTouch", "buttonBTouched", "buttonYTouched"}, usage = "SecondaryTouch")]
		[Preserve]
		public ButtonControl secondaryTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "ThumbProximity")]
		[Preserve]
		public ButtonControl thumbProximity
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "ThumbrestTouch")]
		[Preserve]
		public ButtonControl thumbrestTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Primary2DAxis", "Joystick"}, usage = "Primary2DAxis")]
		[Preserve]
		public Vector2Control thumbstick
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"JoystickOrPadPressed", "thumbstickClick", "joystickClicked"}, usage = "Primary2DAxisClick")]
		[Preserve]
		public ButtonControl thumbstickClicked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"JoystickOrPadTouched", "thumbstickTouch", "joystickTouched"}, usage = "Primary2DAxisTouch")]
		[Preserve]
		public ButtonControl thumbstickTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 32, usage = "TrackingState")]
		[Preserve]
		public IntegerControl trackingState
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "Trigger")]
		[Preserve]
		public AxisControl trigger
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "TriggerCurl")]
		[Preserve]
		public AxisControl triggerCurl
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "TriggerForce")]
		[Preserve]
		public AxisControl triggerForce
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"indexButton", "indexTouched", "triggerbutton"}, usage = "TriggerButton")]
		[Preserve]
		public ButtonControl triggerPressed
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "TriggerProximity")]
		[Preserve]
		public ButtonControl triggerProximity
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "TriggerSlide")]
		[Preserve]
		public AxisControl triggerSlide
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"indexTouch", "indexNearTouched"}, usage = "TriggerTouch")]
		[Preserve]
		public ButtonControl triggerTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public QuestTouchPlusController() { }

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
		public ButtonControl get_menu() { }

		[CompilerGenerated]
		public PoseControl get_pointer() { }

		[CompilerGenerated]
		public Vector3Control get_pointerPosition() { }

		[CompilerGenerated]
		public QuaternionControl get_pointerRotation() { }

		[CompilerGenerated]
		public ButtonControl get_primaryButton() { }

		[CompilerGenerated]
		public ButtonControl get_primaryTouched() { }

		[CompilerGenerated]
		public ButtonControl get_secondaryButton() { }

		[CompilerGenerated]
		public ButtonControl get_secondaryTouched() { }

		[CompilerGenerated]
		public ButtonControl get_thumbProximity() { }

		[CompilerGenerated]
		public ButtonControl get_thumbrestTouched() { }

		[CompilerGenerated]
		public Vector2Control get_thumbstick() { }

		[CompilerGenerated]
		public ButtonControl get_thumbstickClicked() { }

		[CompilerGenerated]
		public ButtonControl get_thumbstickTouched() { }

		[CompilerGenerated]
		public IntegerControl get_trackingState() { }

		[CompilerGenerated]
		public AxisControl get_trigger() { }

		[CompilerGenerated]
		public AxisControl get_triggerCurl() { }

		[CompilerGenerated]
		public AxisControl get_triggerForce() { }

		[CompilerGenerated]
		public ButtonControl get_triggerPressed() { }

		[CompilerGenerated]
		public ButtonControl get_triggerProximity() { }

		[CompilerGenerated]
		public AxisControl get_triggerSlide() { }

		[CompilerGenerated]
		public ButtonControl get_triggerTouched() { }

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
		private void set_menu(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pointer(PoseControl value) { }

		[CompilerGenerated]
		private void set_pointerPosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_pointerRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_primaryButton(ButtonControl value) { }

		[CompilerGenerated]
		private void set_primaryTouched(ButtonControl value) { }

		[CompilerGenerated]
		private void set_secondaryButton(ButtonControl value) { }

		[CompilerGenerated]
		private void set_secondaryTouched(ButtonControl value) { }

		[CompilerGenerated]
		private void set_thumbProximity(ButtonControl value) { }

		[CompilerGenerated]
		private void set_thumbrestTouched(ButtonControl value) { }

		[CompilerGenerated]
		private void set_thumbstick(Vector2Control value) { }

		[CompilerGenerated]
		private void set_thumbstickClicked(ButtonControl value) { }

		[CompilerGenerated]
		private void set_thumbstickTouched(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackingState(IntegerControl value) { }

		[CompilerGenerated]
		private void set_trigger(AxisControl value) { }

		[CompilerGenerated]
		private void set_triggerCurl(AxisControl value) { }

		[CompilerGenerated]
		private void set_triggerForce(AxisControl value) { }

		[CompilerGenerated]
		private void set_triggerPressed(ButtonControl value) { }

		[CompilerGenerated]
		private void set_triggerProximity(ButtonControl value) { }

		[CompilerGenerated]
		private void set_triggerSlide(AxisControl value) { }

		[CompilerGenerated]
		private void set_triggerTouched(ButtonControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string hapticTrigger = null; //Field offset: 0x0
	public const string thumbProximity = null; //Field offset: 0x0
	public const string triggerProximity = null; //Field offset: 0x0
	public const string triggerSlide = null; //Field offset: 0x0
	public const string triggerCurl = null; //Field offset: 0x0
	public const string stylusForce = null; //Field offset: 0x0
	public const string thumbrestForce = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string thumbrest = null; //Field offset: 0x0
	public const string thumbstickTouch = null; //Field offset: 0x0
	public const string thumbstickClick = null; //Field offset: 0x0
	public const string hapticThumb = null; //Field offset: 0x0
	public const string thumbstick = null; //Field offset: 0x0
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
	public const string triggerTouch = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public MetaQuestTouchProControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

