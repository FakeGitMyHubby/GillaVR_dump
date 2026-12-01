namespace UnityEngine.InputSystem.LowLevel;

public struct GamepadState : IGrouping<TKey, TElement>
{
	internal const string ButtonSouthShortDisplayName = null; //Field offset: 0x0
	internal const string ButtonNorthShortDisplayName = null; //Field offset: 0x0
	internal const string ButtonWestShortDisplayName = null; //Field offset: 0x0
	internal const string ButtonEastShortDisplayName = null; //Field offset: 0x0
	public uint buttons; //Field offset: 0x0
	public Vector2 leftStick; //Field offset: 0x4
	public Vector2 rightStick; //Field offset: 0xC
	public float leftTrigger; //Field offset: 0x14
	public float rightTrigger; //Field offset: 0x18

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC Format
	{
		 get { } //Length: 48
	}

	public GamepadState(GamepadButton[] buttons) { }

	public FourCC get_format() { }

	public static FourCC get_Format() { }

	public GamepadState WithButton(GamepadButton button, bool value = null) { }

}

