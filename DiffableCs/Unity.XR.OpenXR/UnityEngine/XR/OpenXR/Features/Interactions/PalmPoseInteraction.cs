namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class PalmPoseInteraction : OpenXRInteractionFeature
{
	public class OculusTouchController : XRControllerWithRumble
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

		public ButtonControl triggerPressed
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl triggerTouched
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public OculusTouchController() { }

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

		public ButtonControl get_thumbrestTouched() { }

		public Vector2Control get_thumbstick() { }

		public ButtonControl get_thumbstickClicked() { }

		public ButtonControl get_thumbstickTouched() { }

		public IntegerControl get_trackingState() { }

		public AxisControl get_trigger() { }

		public ButtonControl get_triggerPressed() { }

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

		private void set_thumbrestTouched(ButtonControl value) { }

		private void set_thumbstick(Vector2Control value) { }

		private void set_thumbstickClicked(ButtonControl value) { }

		private void set_thumbstickTouched(ButtonControl value) { }

		private void set_trackingState(IntegerControl value) { }

		private void set_trigger(AxisControl value) { }

		private void set_triggerPressed(ButtonControl value) { }

		private void set_triggerTouched(ButtonControl value) { }

	}

	public class PalmPose : XRController
	{
		private PoseControl <palmPose>k__BackingField; //Field offset: 0x1A8
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x1B0
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x1B8
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x1C0
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x1C8
		private Vector3Control <palmPosition>k__BackingField; //Field offset: 0x1D0
		private QuaternionControl <palmRotation>k__BackingField; //Field offset: 0x1D8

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

		public PoseControl palmPose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector3Control palmPosition
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuaternionControl palmRotation
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public IntegerControl trackingState
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PalmPose() { }

		protected override void FinishSetup() { }

		public Vector3Control get_devicePosition() { }

		public QuaternionControl get_deviceRotation() { }

		public ButtonControl get_isTracked() { }

		public PoseControl get_palmPose() { }

		public Vector3Control get_palmPosition() { }

		public QuaternionControl get_palmRotation() { }

		public IntegerControl get_trackingState() { }

		private void set_devicePosition(Vector3Control value) { }

		private void set_deviceRotation(QuaternionControl value) { }

		private void set_isTracked(ButtonControl value) { }

		private void set_palmPose(PoseControl value) { }

		private void set_palmPosition(Vector3Control value) { }

		private void set_palmRotation(QuaternionControl value) { }

		private void set_trackingState(IntegerControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string palmPose = null; //Field offset: 0x0
	public const string gripSurfacePose = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0
	public const string extensionString = null; //Field offset: 0x0

	protected internal override bool IsAdditive
	{
		 get { } //Length: 8
	}

	public PalmPoseInteraction() { }

	protected internal override void AddAdditiveActions(List<ActionMapConfig> actionMaps, ActionMapConfig additiveMap) { }

	internal List<ActionBinding> AddBindingBasedOnRuntimeAPIVersion() { }

	protected internal override bool get_IsAdditive() { }

	protected override string GetDeviceLayoutName() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

