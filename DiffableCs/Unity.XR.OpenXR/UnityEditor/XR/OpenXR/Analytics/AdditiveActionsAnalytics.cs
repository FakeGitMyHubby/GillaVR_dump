namespace UnityEditor.XR.OpenXR.Analytics;

internal static class AdditiveActionsAnalytics
{
	internal static class NativeApi
	{
		[InputControlLayout(displayName = "Index Controller (OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"})]
		[Preserve]
		public class ValveIndexController : XRControllerWithRumble
		{
			[CompilerGenerated]
			private ButtonControl <system>k__BackingField; //Field offset: 0x1A8
			[CompilerGenerated]
			private ButtonControl <systemTouched>k__BackingField; //Field offset: 0x1B0
			[CompilerGenerated]
			private ButtonControl <primaryButton>k__BackingField; //Field offset: 0x1B8
			[CompilerGenerated]
			private ButtonControl <primaryTouched>k__BackingField; //Field offset: 0x1C0
			[CompilerGenerated]
			private ButtonControl <secondaryButton>k__BackingField; //Field offset: 0x1C8
			[CompilerGenerated]
			private ButtonControl <secondaryTouched>k__BackingField; //Field offset: 0x1D0
			[CompilerGenerated]
			private AxisControl <grip>k__BackingField; //Field offset: 0x1D8
			[CompilerGenerated]
			private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1E0
			[CompilerGenerated]
			private AxisControl <gripForce>k__BackingField; //Field offset: 0x1E8
			[CompilerGenerated]
			private AxisControl <trigger>k__BackingField; //Field offset: 0x1F0
			[CompilerGenerated]
			private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1F8
			[CompilerGenerated]
			private ButtonControl <triggerTouched>k__BackingField; //Field offset: 0x200
			[CompilerGenerated]
			private Vector2Control <thumbstick>k__BackingField; //Field offset: 0x208
			[CompilerGenerated]
			private ButtonControl <thumbstickClicked>k__BackingField; //Field offset: 0x210
			[CompilerGenerated]
			private ButtonControl <thumbstickTouched>k__BackingField; //Field offset: 0x218
			[CompilerGenerated]
			private Vector2Control <trackpad>k__BackingField; //Field offset: 0x220
			[CompilerGenerated]
			private ButtonControl <trackpadTouched>k__BackingField; //Field offset: 0x228
			[CompilerGenerated]
			private AxisControl <trackpadForce>k__BackingField; //Field offset: 0x230
			[CompilerGenerated]
			private PoseControl <devicePose>k__BackingField; //Field offset: 0x238
			[CompilerGenerated]
			private PoseControl <pointer>k__BackingField; //Field offset: 0x240
			[CompilerGenerated]
			private ButtonControl <isTracked>k__BackingField; //Field offset: 0x248
			[CompilerGenerated]
			private IntegerControl <trackingState>k__BackingField; //Field offset: 0x250
			[CompilerGenerated]
			private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x258
			[CompilerGenerated]
			private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x260
			[CompilerGenerated]
			private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x268
			[CompilerGenerated]
			private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x270
			[CompilerGenerated]
			private HapticControl <haptic>k__BackingField; //Field offset: 0x278

			[InputControl(offset = 0, aliases = new IL2CPP_TYPE_STRING[] {"device", "gripPose"}, usage = "Device")]
			[Preserve]
			public PoseControl devicePose
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(offset = 60, alias = "gripPosition")]
			[Preserve]
			public Vector3Control devicePosition
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(offset = 72, alias = "gripOrientation")]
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

			[InputControl(alias = "squeezeForce", usage = "GripForce")]
			[Preserve]
			public AxisControl gripForce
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

			[InputControl(offset = 53)]
			[Preserve]
			public ButtonControl isTracked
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

			[InputControl(offset = 120)]
			[Preserve]
			public Vector3Control pointerPosition
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(offset = 132, alias = "pointerOrientation")]
			[Preserve]
			public QuaternionControl pointerRotation
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(usage = "PrimaryButton")]
			[Preserve]
			public ButtonControl primaryButton
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(usage = "PrimaryTouch")]
			[Preserve]
			public ButtonControl primaryTouched
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(usage = "SecondaryButton")]
			[Preserve]
			public ButtonControl secondaryButton
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(usage = "SecondaryTouch")]
			[Preserve]
			public ButtonControl secondaryTouched
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(alias = "systemButton", usage = "MenuButton")]
			[Preserve]
			public ButtonControl system
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(usage = "MenuTouch")]
			[Preserve]
			public ButtonControl systemTouched
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"joystick", "Primary2DAxis"}, usage = "Primary2DAxis")]
			[Preserve]
			public Vector2Control thumbstick
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(alias = "joystickClicked", usage = "Primary2DAxisClick")]
			[Preserve]
			public ButtonControl thumbstickClicked
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(alias = "joystickTouched", usage = "Primary2DAxisTouch")]
			[Preserve]
			public ButtonControl thumbstickTouched
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(offset = 56)]
			[Preserve]
			public IntegerControl trackingState
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(aliases = new IL2CPP_TYPE_STRING[] {"touchpad", "Secondary2DAxis"}, usage = "Secondary2DAxis")]
			[Preserve]
			public Vector2Control trackpad
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(alias = "touchpadForce", usage = "Secondary2DAxisForce")]
			[Preserve]
			public AxisControl trackpadForce
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(alias = "touchpadTouched", usage = "Secondary2DAxisTouch")]
			[Preserve]
			public ButtonControl trackpadTouched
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

			[InputControl(usage = "TriggerButton")]
			[Preserve]
			public ButtonControl triggerPressed
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			[InputControl(usage = "TriggerTouch")]
			[Preserve]
			public ButtonControl triggerTouched
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				private set { } //Length: 16
			}

			public ValveIndexController() { }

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
			public AxisControl get_gripForce() { }

			[CompilerGenerated]
			public ButtonControl get_gripPressed() { }

			[CompilerGenerated]
			public HapticControl get_haptic() { }

			[CompilerGenerated]
			public ButtonControl get_isTracked() { }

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
			public ButtonControl get_system() { }

			[CompilerGenerated]
			public ButtonControl get_systemTouched() { }

			[CompilerGenerated]
			public Vector2Control get_thumbstick() { }

			[CompilerGenerated]
			public ButtonControl get_thumbstickClicked() { }

			[CompilerGenerated]
			public ButtonControl get_thumbstickTouched() { }

			[CompilerGenerated]
			public IntegerControl get_trackingState() { }

			[CompilerGenerated]
			public Vector2Control get_trackpad() { }

			[CompilerGenerated]
			public AxisControl get_trackpadForce() { }

			[CompilerGenerated]
			public ButtonControl get_trackpadTouched() { }

			[CompilerGenerated]
			public AxisControl get_trigger() { }

			[CompilerGenerated]
			public ButtonControl get_triggerPressed() { }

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
			private void set_gripForce(AxisControl value) { }

			[CompilerGenerated]
			private void set_gripPressed(ButtonControl value) { }

			[CompilerGenerated]
			private void set_haptic(HapticControl value) { }

			[CompilerGenerated]
			private void set_isTracked(ButtonControl value) { }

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
			private void set_system(ButtonControl value) { }

			[CompilerGenerated]
			private void set_systemTouched(ButtonControl value) { }

			[CompilerGenerated]
			private void set_thumbstick(Vector2Control value) { }

			[CompilerGenerated]
			private void set_thumbstickClicked(ButtonControl value) { }

			[CompilerGenerated]
			private void set_thumbstickTouched(ButtonControl value) { }

			[CompilerGenerated]
			private void set_trackingState(IntegerControl value) { }

			[CompilerGenerated]
			private void set_trackpad(Vector2Control value) { }

			[CompilerGenerated]
			private void set_trackpadForce(AxisControl value) { }

			[CompilerGenerated]
			private void set_trackpadTouched(ButtonControl value) { }

			[CompilerGenerated]
			private void set_trigger(AxisControl value) { }

			[CompilerGenerated]
			private void set_triggerPressed(ButtonControl value) { }

			[CompilerGenerated]
			private void set_triggerTouched(ButtonControl value) { }

		}


		internal static bool xr_performance_settings_setEventCallback(XrPerformanceNotificationDelegate callback) { }

		internal static bool xr_performance_settings_setPerformanceLevel(PerformanceDomain domain, PerformanceLevelHint level) { }

	}

	private struct Payload : T
	{
		public string additive_profile_name; //Field offset: 0x0
		public string[] augmented_profiles; //Field offset: 0x8
		public string[] additive_action_names; //Field offset: 0x10

	}

	private const string kVendorKey = null; //Field offset: 0x0
	private const string kEventName = null; //Field offset: 0x0
	private const int kVersion = null; //Field offset: 0x0
	private const int kMaxPerHour = null; //Field offset: 0x0
	private const int kMaxItems = null; //Field offset: 0x0

	public static void Send(string additiveProfileName, string[] augmentedProfiles, string[] additiveActionNames) { }

}

