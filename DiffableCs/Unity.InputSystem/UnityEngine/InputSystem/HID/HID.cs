namespace UnityEngine.InputSystem.HID;

public class HID : InputDevice
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<HIDElementDescriptor> <>9__4_0; //Field offset: 0x8
		public static Predicate<HIDElementDescriptor> <>9__4_1; //Field offset: 0x10
		public static Func<ControlItem, string> <>9__4_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <Build>b__4_0(HIDElementDescriptor element) { }

		internal bool <Build>b__4_1(HIDElementDescriptor element) { }

		internal string <Build>b__4_2(ControlItem x) { }

	}

	public enum Button : int
	{
		Undefined = null,
		Primary = null,
		Secondary = null,
		Tertiary = null,
	}

	public enum GenericDesktop : int
	{
		Undefined = null,
		Pointer = null,
		Mouse = null,
		Joystick = null,
		Gamepad = null,
		Keyboard = null,
		Keypad = null,
		MultiAxisController = null,
		TabletPCControls = null,
		AssistiveControl = null,
		X = null,
		Y = null,
		Z = null,
		Rx = null,
		Ry = null,
		Rz = null,
		Slider = null,
		Dial = null,
		Wheel = null,
		HatSwitch = null,
		CountedBuffer = null,
		ByteCount = null,
		MotionWakeup = null,
		Start = null,
		Select = null,
		Vx = null,
		Vy = null,
		Vz = null,
		Vbrx = null,
		Vbry = null,
		Vbrz = null,
		Vno = null,
		FeatureNotification = null,
		ResolutionMultiplier = null,
		SystemControl = null,
		SystemPowerDown = null,
		SystemSleep = null,
		SystemWakeUp = null,
		SystemContextMenu = null,
		SystemMainMenu = null,
		SystemAppMenu = null,
		SystemMenuHelp = null,
		SystemMenuExit = null,
		SystemMenuSelect = null,
		SystemMenuRight = null,
		SystemMenuLeft = null,
		SystemMenuUp = null,
		SystemMenuDown = null,
		SystemColdRestart = null,
		SystemWarmRestart = null,
		DpadUp = null,
		DpadDown = null,
		DpadRight = null,
		DpadLeft = null,
		SystemDock = null,
		SystemUndock = null,
		SystemSetup = null,
		SystemBreak = null,
		SystemDebuggerBreak = null,
		ApplicationBreak = null,
		ApplicationDebuggerBreak = null,
		SystemSpeakerMute = null,
		SystemHibernate = null,
		SystemDisplayInvert = null,
		SystemDisplayInternal = null,
		SystemDisplayExternal = null,
		SystemDisplayBoth = null,
		SystemDisplayDual = null,
		SystemDisplayToggleIntExt = null,
		SystemDisplaySwapPrimarySecondary = null,
		SystemDisplayLCDAutoScale = null,
	}

	public struct HIDCollectionDescriptor
	{
		public HIDCollectionType type; //Field offset: 0x0
		public int usage; //Field offset: 0x4
		public UsagePage usagePage; //Field offset: 0x8
		public int parent; //Field offset: 0xC
		public int childCount; //Field offset: 0x10
		public int firstChild; //Field offset: 0x14

	}

	public enum HIDCollectionType : int
	{
		Physical = null,
		Application = null,
		Logical = null,
		Report = null,
		NamedArray = null,
		UsageSwitch = null,
		UsageModifier = null,
	}

	public struct HIDDeviceDescriptor
	{
		public int vendorId; //Field offset: 0x0
		public int productId; //Field offset: 0x4
		public int usage; //Field offset: 0x8
		public UsagePage usagePage; //Field offset: 0xC
		public int inputReportSize; //Field offset: 0x10
		public int outputReportSize; //Field offset: 0x14
		public int featureReportSize; //Field offset: 0x18
		public HIDElementDescriptor[] elements; //Field offset: 0x20
		public HIDCollectionDescriptor[] collections; //Field offset: 0x28

		public static HIDDeviceDescriptor FromJson(string json) { }

		public string ToJson() { }

	}

	public struct HIDDeviceDescriptorBuilder
	{
		public UsagePage usagePage; //Field offset: 0x0
		public int usage; //Field offset: 0x4
		private int m_CurrentReportId; //Field offset: 0x8
		private HIDReportType m_CurrentReportType; //Field offset: 0xC
		private int m_CurrentReportOffsetInBits; //Field offset: 0x10
		private List<HIDElementDescriptor> m_Elements; //Field offset: 0x18
		private List<HIDCollectionDescriptor> m_Collections; //Field offset: 0x20
		private int m_InputReportSize; //Field offset: 0x28
		private int m_OutputReportSize; //Field offset: 0x2C
		private int m_FeatureReportSize; //Field offset: 0x30

		public HIDDeviceDescriptorBuilder(UsagePage usagePage, int usage) { }

		public HIDDeviceDescriptorBuilder(GenericDesktop usage) { }

		public HIDDeviceDescriptorBuilder AddElement(UsagePage usagePage, int usage, int sizeInBits) { }

		public HIDDeviceDescriptorBuilder AddElement(GenericDesktop usage, int sizeInBits) { }

		public HIDDeviceDescriptor Finish() { }

		public HIDDeviceDescriptorBuilder StartReport(HIDReportType reportType, int reportId = null) { }

		public HIDDeviceDescriptorBuilder WithLogicalMinMax(int min, int max) { }

		public HIDDeviceDescriptorBuilder WithPhysicalMinMax(int min, int max) { }

	}

	public struct HIDElementDescriptor
	{
		public int usage; //Field offset: 0x0
		public UsagePage usagePage; //Field offset: 0x4
		public int unit; //Field offset: 0x8
		public int unitExponent; //Field offset: 0xC
		public int logicalMin; //Field offset: 0x10
		public int logicalMax; //Field offset: 0x14
		public int physicalMin; //Field offset: 0x18
		public int physicalMax; //Field offset: 0x1C
		public HIDReportType reportType; //Field offset: 0x20
		public int collectionIndex; //Field offset: 0x24
		public int reportId; //Field offset: 0x28
		public int reportSizeInBits; //Field offset: 0x2C
		public int reportOffsetInBits; //Field offset: 0x30
		public HIDElementFlags flags; //Field offset: 0x34
		public Nullable<int> usageMin; //Field offset: 0x38
		public Nullable<int> usageMax; //Field offset: 0x40

		public bool hasNullState
		{
			 get { } //Length: 12
		}

		public bool hasPreferredState
		{
			 get { } //Length: 16
		}

		public bool isArray
		{
			 get { } //Length: 16
		}

		public bool isConstant
		{
			 get { } //Length: 12
		}

		public bool isNonLinear
		{
			 get { } //Length: 12
		}

		public bool isRelative
		{
			 get { } //Length: 12
		}

		internal bool isSigned
		{
			 get { } //Length: 12
		}

		public bool isWrapping
		{
			 get { } //Length: 12
		}

		internal float maxFloatValue
		{
			 get { } //Length: 164
		}

		internal float minFloatValue
		{
			 get { } //Length: 156
		}

		internal void AddChildControls(ref HIDElementDescriptor element, string controlName, ref Builder builder) { }

		private string DetermineAxisNormalizationParameters() { }

		internal PrimitiveValue DetermineDefaultState() { }

		internal string DetermineDisplayName() { }

		internal FourCC DetermineFormat() { }

		internal string DetermineLayout() { }

		internal string DetermineName() { }

		internal string DetermineParameters() { }

		internal string DetermineProcessors() { }

		internal InternedString[] DetermineUsages() { }

		public bool get_hasNullState() { }

		public bool get_hasPreferredState() { }

		public bool get_isArray() { }

		public bool get_isConstant() { }

		public bool get_isNonLinear() { }

		public bool get_isRelative() { }

		internal bool get_isSigned() { }

		public bool get_isWrapping() { }

		internal float get_maxFloatValue() { }

		internal float get_minFloatValue() { }

		public bool Is(UsagePage usagePage, int usage) { }

		internal bool IsUsableElement() { }

	}

	[Flags]
	public enum HIDElementFlags : int
	{
		Constant = null,
		Variable = null,
		Relative = null,
		Wrap = null,
		NonLinear = null,
		NoPreferred = null,
		NullState = null,
		Volatile = null,
		BufferedBytes = null,
	}

	private class HIDLayoutBuilder
	{
		public enum Behaviour : int
		{
			RelativePositionWithStaticOrigin = null,
			ExactPositionWithStaticOrigin = null,
			ExactPositionWithDynamicOrigin = null,
		}

		public string displayName; //Field offset: 0x10
		public HIDDeviceDescriptor hidDescriptor; //Field offset: 0x18
		public string parentLayout; //Field offset: 0x48
		public Type deviceType; //Field offset: 0x50

		public HIDLayoutBuilder() { }

		public InputControlLayout Build() { }

	}

	public enum HIDReportType : int
	{
		Unknown = null,
		Input = null,
		Output = null,
		Feature = null,
	}

	public enum Simulation : int
	{
		Undefined = null,
		FlightSimulationDevice = null,
		AutomobileSimulationDevice = null,
		TankSimulationDevice = null,
		SpaceshipSimulationDevice = null,
		SubmarineSimulationDevice = null,
		SailingSimulationDevice = null,
		MotorcycleSimulationDevice = null,
		SportsSimulationDevice = null,
		AirplaneSimulationDevice = null,
		HelicopterSimulationDevice = null,
		MagicCarpetSimulationDevice = null,
		BicylcleSimulationDevice = null,
		FlightControlStick = null,
		FlightStick = null,
		CyclicControl = null,
		CyclicTrim = null,
		FlightYoke = null,
		TrackControl = null,
		Aileron = null,
		AileronTrim = null,
		AntiTorqueControl = null,
		AutopilotEnable = null,
		ChaffRelease = null,
		CollectiveControl = null,
		DiveBreak = null,
		ElectronicCountermeasures = null,
		Elevator = null,
		ElevatorTrim = null,
		Rudder = null,
		Throttle = null,
		FlightCommunications = null,
		FlareRelease = null,
		LandingGear = null,
		ToeBreak = null,
		Trigger = null,
		WeaponsArm = null,
		WeaponsSelect = null,
		WingFlaps = null,
		Accelerator = null,
		Brake = null,
		Clutch = null,
		Shifter = null,
		Steering = null,
		TurretDirection = null,
		BarrelElevation = null,
		DivePlane = null,
		Ballast = null,
		BicycleCrank = null,
		HandleBars = null,
		FrontBrake = null,
		RearBrake = null,
	}

	public enum UsagePage : int
	{
		Undefined = null,
		GenericDesktop = null,
		Simulation = null,
		VRControls = null,
		SportControls = null,
		GameControls = null,
		GenericDeviceControls = null,
		Keyboard = null,
		LEDs = null,
		Button = null,
		Ordinal = null,
		Telephony = null,
		Consumer = null,
		Digitizer = null,
		PID = null,
		Unicode = null,
		AlphanumericDisplay = null,
		MedicalInstruments = null,
		Monitor = null,
		Power = null,
		BarCodeScanner = null,
		MagneticStripeReader = null,
		Camera = null,
		Arcade = null,
		VendorDefined = null,
	}

	internal const string kHIDInterface = null; //Field offset: 0x0
	internal const string kHIDNamespace = null; //Field offset: 0x0
	private static readonly ProfilerMarker k_HIDParseDescriptorFallback; //Field offset: 0x0
	private bool m_HaveParsedHIDDescriptor; //Field offset: 0x188
	private HIDDeviceDescriptor m_HIDDescriptor; //Field offset: 0x190

	public HIDDeviceDescriptor hidDescriptor
	{
		 get { } //Length: 168
	}

	public static FourCC QueryHIDParsedReportDescriptorDeviceCommandType
	{
		 get { } //Length: 48
	}

	public static FourCC QueryHIDReportDescriptorDeviceCommandType
	{
		 get { } //Length: 48
	}

	public static FourCC QueryHIDReportDescriptorSizeDeviceCommandType
	{
		 get { } //Length: 48
	}

	private static HID() { }

	public HID() { }

	public HIDDeviceDescriptor get_hidDescriptor() { }

	public static FourCC get_QueryHIDParsedReportDescriptorDeviceCommandType() { }

	public static FourCC get_QueryHIDReportDescriptorDeviceCommandType() { }

	public static FourCC get_QueryHIDReportDescriptorSizeDeviceCommandType() { }

	internal static string OnFindLayoutForDevice(ref InputDeviceDescription description, string matchedLayout, InputDeviceExecuteCommandDelegate executeDeviceCommand) { }

	internal static HIDDeviceDescriptor ReadHIDDeviceDescriptor(ref InputDeviceDescription deviceDescription, InputDeviceExecuteCommandDelegate executeCommandDelegate) { }

	public static string UsagePageToString(UsagePage usagePage) { }

	public static string UsageToString(UsagePage usagePage, int usage) { }

}

