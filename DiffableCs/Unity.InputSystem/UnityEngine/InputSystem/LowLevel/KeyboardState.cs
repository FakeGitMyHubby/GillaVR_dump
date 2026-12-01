namespace UnityEngine.InputSystem.LowLevel;

public struct KeyboardState : T
{
	public enum Button : int
	{
		HatSwitchUp = null,
		HatSwitchDown = null,
		HatSwitchLeft = null,
		HatSwitchRight = null,
		Trigger = null,
	}

	private const int kSizeInBits = null; //Field offset: 0x0
	internal const int kSizeInBytes = null; //Field offset: 0x0
	public <keys>e__FixedBuffer keys; //Field offset: 0x0

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC Format
	{
		 get { } //Length: 48
	}

	public KeyboardState(Key[] pressedKeys) { }

	public KeyboardState(bool IMESelected, Key[] pressedKeys) { }

	internal bool Get(Key key) { }

	public FourCC get_format() { }

	public static FourCC get_Format() { }

	public void Press(Key key) { }

	public void Release(Key key) { }

	public void Set(Key key, bool state) { }

}

