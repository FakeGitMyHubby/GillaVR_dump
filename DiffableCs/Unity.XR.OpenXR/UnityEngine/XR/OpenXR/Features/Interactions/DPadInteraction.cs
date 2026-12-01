namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class DPadInteraction : OpenXRInteractionFeature
{
	public class AndroidMouseInteraction : InputDevice
	{
		private ButtonControl <click>k__BackingField; //Field offset: 0x188
		private ButtonControl <secondaryClick>k__BackingField; //Field offset: 0x190
		private ButtonControl <tertiaryClick>k__BackingField; //Field offset: 0x198
		private Vector2Control <scroll>k__BackingField; //Field offset: 0x1A0

		public ButtonControl click
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector2Control scroll
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl secondaryClick
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl tertiaryClick
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AndroidMouseInteraction() { }

		protected override void FinishSetup() { }

		public ButtonControl get_click() { }

		public Vector2Control get_scroll() { }

		public ButtonControl get_secondaryClick() { }

		public ButtonControl get_tertiaryClick() { }

		private void set_click(ButtonControl value) { }

		private void set_scroll(Vector2Control value) { }

		private void set_secondaryClick(ButtonControl value) { }

		private void set_tertiaryClick(ButtonControl value) { }

	}

	public class DPad : XRController
	{
		private ButtonControl <thumbstickDpadUp>k__BackingField; //Field offset: 0x1A8
		private ButtonControl <thumbstickDpadDown>k__BackingField; //Field offset: 0x1B0
		private ButtonControl <thumbstickDpadLeft>k__BackingField; //Field offset: 0x1B8
		private ButtonControl <thumbstickDpadRight>k__BackingField; //Field offset: 0x1C0
		private ButtonControl <trackpadDpadUp>k__BackingField; //Field offset: 0x1C8
		private ButtonControl <trackpadDpadDown>k__BackingField; //Field offset: 0x1D0
		private ButtonControl <trackpadDpadLeft>k__BackingField; //Field offset: 0x1D8
		private ButtonControl <trackpadDpadRight>k__BackingField; //Field offset: 0x1E0
		private ButtonControl <trackpadDpadCenter>k__BackingField; //Field offset: 0x1E8

		public ButtonControl thumbstickDpadDown
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl thumbstickDpadLeft
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl thumbstickDpadRight
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl thumbstickDpadUp
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl trackpadDpadCenter
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl trackpadDpadDown
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl trackpadDpadLeft
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl trackpadDpadRight
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl trackpadDpadUp
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public DPad() { }

		protected override void FinishSetup() { }

		public ButtonControl get_thumbstickDpadDown() { }

		public ButtonControl get_thumbstickDpadLeft() { }

		public ButtonControl get_thumbstickDpadRight() { }

		public ButtonControl get_thumbstickDpadUp() { }

		public ButtonControl get_trackpadDpadCenter() { }

		public ButtonControl get_trackpadDpadDown() { }

		public ButtonControl get_trackpadDpadLeft() { }

		public ButtonControl get_trackpadDpadRight() { }

		public ButtonControl get_trackpadDpadUp() { }

		private void set_thumbstickDpadDown(ButtonControl value) { }

		private void set_thumbstickDpadLeft(ButtonControl value) { }

		private void set_thumbstickDpadRight(ButtonControl value) { }

		private void set_thumbstickDpadUp(ButtonControl value) { }

		private void set_trackpadDpadCenter(ButtonControl value) { }

		private void set_trackpadDpadDown(ButtonControl value) { }

		private void set_trackpadDpadLeft(ButtonControl value) { }

		private void set_trackpadDpadRight(ButtonControl value) { }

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

