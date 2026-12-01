namespace UnityEngine.InputSystem.LowLevel;

public struct MouseState : IIndexable<T>
{
	public Vector2 position; //Field offset: 0x0
	public Vector2 delta; //Field offset: 0x8
	public Vector2 scroll; //Field offset: 0x10
	public ushort buttons; //Field offset: 0x18
	public ushort displayIndex; //Field offset: 0x1A
	public ushort clickCount; //Field offset: 0x1C

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC Format
	{
		 get { } //Length: 48
	}

	public FourCC get_format() { }

	public static FourCC get_Format() { }

	public MouseState WithButton(MouseButton button, bool state = null) { }

}

