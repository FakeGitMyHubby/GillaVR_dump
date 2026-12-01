namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class HandCommonPosesInteraction : OpenXRInteractionFeature
{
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

	public class HandInteractionPoses : OpenXRDevice
	{
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x188
		private PoseControl <pointer>k__BackingField; //Field offset: 0x190
		private PoseControl <pokePose>k__BackingField; //Field offset: 0x198
		private PoseControl <pinchPose>k__BackingField; //Field offset: 0x1A0

		public PoseControl devicePose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PoseControl pinchPose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PoseControl pointer
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PoseControl pokePose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public HandInteractionPoses() { }

		protected override void FinishSetup() { }

		public PoseControl get_devicePose() { }

		public PoseControl get_pinchPose() { }

		public PoseControl get_pointer() { }

		public PoseControl get_pokePose() { }

		private void set_devicePose(PoseControl value) { }

		private void set_pinchPose(PoseControl value) { }

		private void set_pointer(PoseControl value) { }

		private void set_pokePose(PoseControl value) { }

	}

	public class ViveController : XRControllerWithRumble
	{
		private ButtonControl <select>k__BackingField; //Field offset: 0x1A8
		private AxisControl <grip>k__BackingField; //Field offset: 0x1B0
		private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1B8
		private ButtonControl <menu>k__BackingField; //Field offset: 0x1C0
		private AxisControl <trigger>k__BackingField; //Field offset: 0x1C8
		private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D0
		private Vector2Control <trackpad>k__BackingField; //Field offset: 0x1D8
		private ButtonControl <trackpadClicked>k__BackingField; //Field offset: 0x1E0
		private ButtonControl <trackpadTouched>k__BackingField; //Field offset: 0x1E8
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

		public Vector2Control trackpad
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl trackpadClicked
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl trackpadTouched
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

		public ViveController() { }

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

		public ButtonControl get_select() { }

		public IntegerControl get_trackingState() { }

		public Vector2Control get_trackpad() { }

		public ButtonControl get_trackpadClicked() { }

		public ButtonControl get_trackpadTouched() { }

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

		private void set_select(ButtonControl value) { }

		private void set_trackingState(IntegerControl value) { }

		private void set_trackpad(Vector2Control value) { }

		private void set_trackpadClicked(ButtonControl value) { }

		private void set_trackpadTouched(ButtonControl value) { }

		private void set_trigger(AxisControl value) { }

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

