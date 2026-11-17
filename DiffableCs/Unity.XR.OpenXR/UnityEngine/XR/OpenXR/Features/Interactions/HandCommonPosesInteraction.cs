namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class HandCommonPosesInteraction : OpenXRInteractionFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DeviceConfig, bool> <>9__17_0; //Field offset: 0x8
		public static Func<ActionConfig, bool> <>9__17_1; //Field offset: 0x10
		public static Func<ActionConfig, bool> <>9__17_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <AddAdditiveActions>b__17_0(DeviceConfig d) { }

		internal bool <AddAdditiveActions>b__17_1(ActionConfig a) { }

		internal bool <AddAdditiveActions>b__17_2(ActionConfig m) { }

	}

	[InputControlLayout(displayName = "Hand Interaction Poses (OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"}, isGenericTypeOfDevice = True)]
	[Preserve]
	public class HandInteractionPoses : OpenXRDevice
	{
		[CompilerGenerated]
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x188
		[CompilerGenerated]
		private PoseControl <pointer>k__BackingField; //Field offset: 0x190
		[CompilerGenerated]
		private PoseControl <pokePose>k__BackingField; //Field offset: 0x198
		[CompilerGenerated]
		private PoseControl <pinchPose>k__BackingField; //Field offset: 0x1A0

		[InputControl(offset = 0, aliases = new IL2CPP_TYPE_STRING[] {"device", "gripPose"}, usage = "Device")]
		[Preserve]
		public PoseControl devicePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 0)]
		[Preserve]
		public PoseControl pinchPose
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

		[InputControl(offset = 0)]
		[Preserve]
		public PoseControl pokePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public HandInteractionPoses() { }

		protected override void FinishSetup() { }

		[CompilerGenerated]
		public PoseControl get_devicePose() { }

		[CompilerGenerated]
		public PoseControl get_pinchPose() { }

		[CompilerGenerated]
		public PoseControl get_pointer() { }

		[CompilerGenerated]
		public PoseControl get_pokePose() { }

		[CompilerGenerated]
		private void set_devicePose(PoseControl value) { }

		[CompilerGenerated]
		private void set_pinchPose(PoseControl value) { }

		[CompilerGenerated]
		private void set_pointer(PoseControl value) { }

		[CompilerGenerated]
		private void set_pokePose(PoseControl value) { }

	}

	[InputControlLayout(displayName = "HTC Vive Controller (OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"})]
	[Preserve]
	public class ViveController : XRControllerWithRumble
	{
		[CompilerGenerated]
		private ButtonControl <select>k__BackingField; //Field offset: 0x1A8
		[CompilerGenerated]
		private AxisControl <grip>k__BackingField; //Field offset: 0x1B0
		[CompilerGenerated]
		private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1B8
		[CompilerGenerated]
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1C0
		[CompilerGenerated]
		private AxisControl <trigger>k__BackingField; //Field offset: 0x1C8
		[CompilerGenerated]
		private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D0
		[CompilerGenerated]
		private Vector2Control <trackpad>k__BackingField; //Field offset: 0x1D8
		[CompilerGenerated]
		private ButtonControl <trackpadClicked>k__BackingField; //Field offset: 0x1E0
		[CompilerGenerated]
		private ButtonControl <trackpadTouched>k__BackingField; //Field offset: 0x1E8
		[CompilerGenerated]
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1F0
		[CompilerGenerated]
		private PoseControl <pointer>k__BackingField; //Field offset: 0x1F8
		[CompilerGenerated]
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x200
		[CompilerGenerated]
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x208
		[CompilerGenerated]
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x210
		[CompilerGenerated]
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x218
		[CompilerGenerated]
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x220
		[CompilerGenerated]
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x228
		[CompilerGenerated]
		private HapticControl <haptic>k__BackingField; //Field offset: 0x230

		[InputControl(offset = 0, aliases = new IL2CPP_TYPE_STRING[] {"device", "gripPose"}, usage = "Device")]
		[Preserve]
		public PoseControl devicePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 32, alias = "gripPosition")]
		[Preserve]
		public Vector3Control devicePosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 44, alias = "gripOrientation")]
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

		[InputControl(offset = 26)]
		[Preserve]
		public ButtonControl isTracked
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

		[InputControl(offset = 0, alias = "aimPose", usage = "Pointer")]
		[Preserve]
		public PoseControl pointer
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 92)]
		[Preserve]
		public Vector3Control pointerPosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 104, alias = "pointerOrientation")]
		[Preserve]
		public QuaternionControl pointerRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Secondary", "selectbutton"}, usage = "SystemButton")]
		[Preserve]
		public ButtonControl select
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 28)]
		[Preserve]
		public IntegerControl trackingState
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"Primary2DAxis", "touchpadaxes", "touchpad"}, usage = "Primary2DAxis")]
		[Preserve]
		public Vector2Control trackpad
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"joystickorpadpressed", "touchpadpressed"}, usage = "Primary2DAxisClick")]
		[Preserve]
		public ButtonControl trackpadClicked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"joystickorpadtouched", "touchpadtouched"}, usage = "Primary2DAxisTouch")]
		[Preserve]
		public ButtonControl trackpadTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(alias = "triggeraxis", usage = "Trigger")]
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

		public ViveController() { }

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
		public ButtonControl get_select() { }

		[CompilerGenerated]
		public IntegerControl get_trackingState() { }

		[CompilerGenerated]
		public Vector2Control get_trackpad() { }

		[CompilerGenerated]
		public ButtonControl get_trackpadClicked() { }

		[CompilerGenerated]
		public ButtonControl get_trackpadTouched() { }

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
		private void set_menu(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pointer(PoseControl value) { }

		[CompilerGenerated]
		private void set_pointerPosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_pointerRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_select(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackingState(IntegerControl value) { }

		[CompilerGenerated]
		private void set_trackpad(Vector2Control value) { }

		[CompilerGenerated]
		private void set_trackpadClicked(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackpadTouched(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trigger(AxisControl value) { }

		[CompilerGenerated]
		private void set_triggerPressed(ButtonControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string poke = null; //Field offset: 0x0
	public const string pinch = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0
	public const string extensionString = null; //Field offset: 0x0

	protected internal override bool IsAdditive
	{
		 get { } //Length: 8
	}

	public HandCommonPosesInteraction() { }

	protected internal override void AddAdditiveActions(List<ActionMapConfig> actionMaps, ActionMapConfig additiveMap) { }

	protected internal override bool get_IsAdditive() { }

	protected override string GetDeviceLayoutName() { }

	protected override InteractionProfileType GetInteractionProfileType() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

