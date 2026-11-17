namespace UnityEngine.InputSystem.XInput;

[InputControlLayout(displayName = "Xbox Controller")]
public class XInputController : Gamepad
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <buffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[Flags]
	public enum DeviceFlags : int
	{
		ForceFeedbackSupported = null,
		Wireless = null,
		VoiceSupported = null,
		PluginModulesSupported = null,
		NoNavigation = null,
	}

	public enum DeviceSubType : int
	{
		Unknown = null,
		Gamepad = null,
		Wheel = null,
		ArcadeStick = null,
		FlightStick = null,
		DancePad = null,
		Guitar = null,
		GuitarAlternate = null,
		DrumKit = null,
		GuitarBass = null,
		ArcadePad = null,
	}

	internal enum DeviceType : int
	{
		Gamepad = null,
	}

	[CompilerGenerated]
	private ButtonControl <menu>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private ButtonControl <view>k__BackingField; //Field offset: 0x210
	private bool m_HaveParsedCapabilities; //Field offset: 0x218
	private DeviceSubType m_SubType; //Field offset: 0x21C
	private DeviceFlags m_Flags; //Field offset: 0x220

	public DeviceFlags flags
	{
		 get { } //Length: 36
	}

	[InputControl(name = "buttonSouth", displayName = "A")]
	[InputControl(name = "buttonEast", displayName = "B")]
	[InputControl(name = "buttonWest", displayName = "X")]
	[InputControl(name = "buttonNorth", displayName = "Y")]
	[InputControl(name = "leftShoulder", displayName = "Left Bumper", shortDisplayName = "LB")]
	[InputControl(name = "rightShoulder", displayName = "Right Bumper", shortDisplayName = "RB")]
	[InputControl(name = "leftTrigger", shortDisplayName = "LT")]
	[InputControl(name = "rightTrigger", shortDisplayName = "RT")]
	[InputControl(name = "start", displayName = "Menu", alias = "menu")]
	[InputControl(name = "select", displayName = "View", alias = "view")]
	public ButtonControl menu
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public DeviceSubType subType
	{
		 get { } //Length: 36
	}

	public ButtonControl view
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public XInputController() { }

	protected override void FinishSetup() { }

	public DeviceFlags get_flags() { }

	[CompilerGenerated]
	public ButtonControl get_menu() { }

	public DeviceSubType get_subType() { }

	[CompilerGenerated]
	public ButtonControl get_view() { }

	private void ParseCapabilities() { }

	[CompilerGenerated]
	protected void set_menu(ButtonControl value) { }

	[CompilerGenerated]
	protected void set_view(ButtonControl value) { }

}

