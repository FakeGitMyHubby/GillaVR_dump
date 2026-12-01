namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class MetaQuestTouchProControllerProfile : OpenXRInteractionFeature
{
	public class QuestTouchPlusController : XRControllerWithRumble
	{
		private Vector2Control <thumbstick>k__BackingField; //Field offset: 0x1A8
		private AxisControl <grip>k__BackingField; //Field offset: 0x1B0
		private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1B8
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1C0
		private ButtonControl <primaryButton>k__BackingField; //Field offset: 0x1C8
		private ButtonControl <primaryTouched>k__BackingField; //Field offset: 0x1D0
		private ButtonControl <secondaryButton>k__BackingField; //Field offset: 0x1D8
		private ButtonControl <secondaryTouched>k__BackingField; //Field offset: 0x1E0
		private AxisControl <trigger>k__BackingField; //Field offset: 0x1E8
		private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1F0
		private ButtonControl <triggerTouched>k__BackingField; //Field offset: 0x1F8
		private ButtonControl <thumbstickClicked>k__BackingField; //Field offset: 0x200
		private ButtonControl <thumbstickTouched>k__BackingField; //Field offset: 0x208
		private ButtonControl <thumbrestTouched>k__BackingField; //Field offset: 0x210
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x218
		private PoseControl <pointer>k__BackingField; //Field offset: 0x220
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x228
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x230
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x238
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x240
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x248
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x250
		private HapticControl <haptic>k__BackingField; //Field offset: 0x258
		private AxisControl <triggerForce>k__BackingField; //Field offset: 0x260
		private AxisControl <triggerCurl>k__BackingField; //Field offset: 0x268
		private AxisControl <triggerSlide>k__BackingField; //Field offset: 0x270
		private ButtonControl <triggerProximity>k__BackingField; //Field offset: 0x278
		private ButtonControl <thumbProximity>k__BackingField; //Field offset: 0x280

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

		public ButtonControl primaryTouched
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl secondaryButton
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl secondaryTouched
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl thumbProximity
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl thumbrestTouched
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

		public ButtonControl thumbstickTouched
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

		public AxisControl triggerCurl
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl triggerForce
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl triggerPressed
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl triggerProximity
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl triggerSlide
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl triggerTouched
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuestTouchPlusController() { }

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

		public ButtonControl get_primaryTouched() { }

		public ButtonControl get_secondaryButton() { }

		public ButtonControl get_secondaryTouched() { }

		public ButtonControl get_thumbProximity() { }

		public ButtonControl get_thumbrestTouched() { }

		public Vector2Control get_thumbstick() { }

		public ButtonControl get_thumbstickClicked() { }

		public ButtonControl get_thumbstickTouched() { }

		public IntegerControl get_trackingState() { }

		public AxisControl get_trigger() { }

		public AxisControl get_triggerCurl() { }

		public AxisControl get_triggerForce() { }

		public ButtonControl get_triggerPressed() { }

		public ButtonControl get_triggerProximity() { }

		public AxisControl get_triggerSlide() { }

		public ButtonControl get_triggerTouched() { }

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

		private void set_primaryTouched(ButtonControl value) { }

		private void set_secondaryButton(ButtonControl value) { }

		private void set_secondaryTouched(ButtonControl value) { }

		private void set_thumbProximity(ButtonControl value) { }

		private void set_thumbrestTouched(ButtonControl value) { }

		private void set_thumbstick(Vector2Control value) { }

		private void set_thumbstickClicked(ButtonControl value) { }

		private void set_thumbstickTouched(ButtonControl value) { }

		private void set_trackingState(IntegerControl value) { }

		private void set_trigger(AxisControl value) { }

		private void set_triggerCurl(AxisControl value) { }

		private void set_triggerForce(AxisControl value) { }

		private void set_triggerPressed(ButtonControl value) { }

		private void set_triggerProximity(ButtonControl value) { }

		private void set_triggerSlide(AxisControl value) { }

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

