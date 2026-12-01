namespace UnityEngine.InputSystem.XInput;

public class XInputController : Gamepad
{
	public struct <buffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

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

	private ButtonControl <menu>k__BackingField; //Field offset: 0x208
	private ButtonControl <view>k__BackingField; //Field offset: 0x210
	private bool m_HaveParsedCapabilities; //Field offset: 0x218
	private DeviceSubType m_SubType; //Field offset: 0x21C
	private DeviceFlags m_Flags; //Field offset: 0x220

	public DeviceFlags flags
	{
		 get { } //Length: 36
	}

	public ButtonControl menu
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public DeviceSubType subType
	{
		 get { } //Length: 36
	}

	public ButtonControl view
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public XInputController() { }

	protected override void FinishSetup() { }

	public DeviceFlags get_flags() { }

	public ButtonControl get_menu() { }

	public DeviceSubType get_subType() { }

	public ButtonControl get_view() { }

	private void ParseCapabilities() { }

	protected void set_menu(ButtonControl value) { }

	protected void set_view(ButtonControl value) { }

}

