namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class DPadInteraction : OpenXRInteractionFeature
{
	[InputControlLayout(displayName = "Android Mouse Interaction (OpenXR)", stateType = typeof(AndroidMouseInteractionState), isGenericTypeOfDevice = True)]
	[Preserve]
	public class AndroidMouseInteraction : InputDevice
	{
		[CompilerGenerated]
		private ButtonControl <click>k__BackingField; //Field offset: 0x188
		[CompilerGenerated]
		private ButtonControl <secondaryClick>k__BackingField; //Field offset: 0x190
		[CompilerGenerated]
		private ButtonControl <tertiaryClick>k__BackingField; //Field offset: 0x198
		[CompilerGenerated]
		private Vector2Control <scroll>k__BackingField; //Field offset: 0x1A0

		[InputControl(layout = "Button", usage = "Click")]
		public ButtonControl click
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public Vector2Control scroll
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public ButtonControl secondaryClick
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public ButtonControl tertiaryClick
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public AndroidMouseInteraction() { }

		protected override void FinishSetup() { }

		[CompilerGenerated]
		public ButtonControl get_click() { }

		[CompilerGenerated]
		public Vector2Control get_scroll() { }

		[CompilerGenerated]
		public ButtonControl get_secondaryClick() { }

		[CompilerGenerated]
		public ButtonControl get_tertiaryClick() { }

		[CompilerGenerated]
		private void set_click(ButtonControl value) { }

		[CompilerGenerated]
		private void set_scroll(Vector2Control value) { }

		[CompilerGenerated]
		private void set_secondaryClick(ButtonControl value) { }

		[CompilerGenerated]
		private void set_tertiaryClick(ButtonControl value) { }

	}

	[InputControlLayout(displayName = "D-Pad Binding (OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"})]
	[Preserve]
	public class DPad : XRController
	{
		[CompilerGenerated]
		private ButtonControl <thumbstickDpadUp>k__BackingField; //Field offset: 0x1A8
		[CompilerGenerated]
		private ButtonControl <thumbstickDpadDown>k__BackingField; //Field offset: 0x1B0
		[CompilerGenerated]
		private ButtonControl <thumbstickDpadLeft>k__BackingField; //Field offset: 0x1B8
		[CompilerGenerated]
		private ButtonControl <thumbstickDpadRight>k__BackingField; //Field offset: 0x1C0
		[CompilerGenerated]
		private ButtonControl <trackpadDpadUp>k__BackingField; //Field offset: 0x1C8
		[CompilerGenerated]
		private ButtonControl <trackpadDpadDown>k__BackingField; //Field offset: 0x1D0
		[CompilerGenerated]
		private ButtonControl <trackpadDpadLeft>k__BackingField; //Field offset: 0x1D8
		[CompilerGenerated]
		private ButtonControl <trackpadDpadRight>k__BackingField; //Field offset: 0x1E0
		[CompilerGenerated]
		private ButtonControl <trackpadDpadCenter>k__BackingField; //Field offset: 0x1E8

		[InputControl]
		[Preserve]
		public ButtonControl thumbstickDpadDown
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl thumbstickDpadLeft
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl thumbstickDpadRight
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl thumbstickDpadUp
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl trackpadDpadCenter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl trackpadDpadDown
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl trackpadDpadLeft
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl trackpadDpadRight
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl]
		[Preserve]
		public ButtonControl trackpadDpadUp
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public DPad() { }

		protected override void FinishSetup() { }

		[CompilerGenerated]
		public ButtonControl get_thumbstickDpadDown() { }

		[CompilerGenerated]
		public ButtonControl get_thumbstickDpadLeft() { }

		[CompilerGenerated]
		public ButtonControl get_thumbstickDpadRight() { }

		[CompilerGenerated]
		public ButtonControl get_thumbstickDpadUp() { }

		[CompilerGenerated]
		public ButtonControl get_trackpadDpadCenter() { }

		[CompilerGenerated]
		public ButtonControl get_trackpadDpadDown() { }

		[CompilerGenerated]
		public ButtonControl get_trackpadDpadLeft() { }

		[CompilerGenerated]
		public ButtonControl get_trackpadDpadRight() { }

		[CompilerGenerated]
		public ButtonControl get_trackpadDpadUp() { }

		[CompilerGenerated]
		private void set_thumbstickDpadDown(ButtonControl value) { }

		[CompilerGenerated]
		private void set_thumbstickDpadLeft(ButtonControl value) { }

		[CompilerGenerated]
		private void set_thumbstickDpadRight(ButtonControl value) { }

		[CompilerGenerated]
		private void set_thumbstickDpadUp(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackpadDpadCenter(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackpadDpadDown(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackpadDpadLeft(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackpadDpadRight(ButtonControl value) { }

		[CompilerGenerated]
		private void set_trackpadDpadUp(ButtonControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string trackpadDpadCenter = null; //Field offset: 0x0
	public const string trackpadDpadRight = null; //Field offset: 0x0
	public const string trackpadDpadLeft = null; //Field offset: 0x0
	public const string trackpadDpadDown = null; //Field offset: 0x0
	public const string trackpadDpadUp = null; //Field offset: 0x0
	public const string thumbstickDpadRight = null; //Field offset: 0x0
	public const string thumbstickDpadLeft = null; //Field offset: 0x0
	public const string thumbstickDpadDown = null; //Field offset: 0x0
	public const string thumbstickDpadUp = null; //Field offset: 0x0
	private const string layoutName = null; //Field offset: 0x0
	public float forceThresholdLeft; //Field offset: 0x6C
	public float forceThresholdReleaseLeft; //Field offset: 0x70
	public float centerRegionLeft; //Field offset: 0x74
	public float wedgeAngleLeft; //Field offset: 0x78
	public bool isStickyLeft; //Field offset: 0x7C
	public float forceThresholdRight; //Field offset: 0x80
	public float forceThresholdReleaseRight; //Field offset: 0x84
	public float centerRegionRight; //Field offset: 0x88
	public float wedgeAngleRight; //Field offset: 0x8C
	public bool isStickyRight; //Field offset: 0x90
	public string[] extensionStrings; //Field offset: 0x98

	protected internal override bool IsAdditive
	{
		 get { } //Length: 8
	}

	public DPadInteraction() { }

	protected internal override void AddAdditiveActions(List<ActionMapConfig> actionMaps, ActionMapConfig additiveMap) { }

	protected internal override bool get_IsAdditive() { }

	protected override string GetDeviceLayoutName() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

