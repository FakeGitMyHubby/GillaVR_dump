namespace UnityEngine.InputSystem.LowLevel;

public struct PenState : T
{
	public Vector2 position; //Field offset: 0x0
	public Vector2 delta; //Field offset: 0x8
	public Vector2 tilt; //Field offset: 0x10
	public float pressure; //Field offset: 0x18
	public float twist; //Field offset: 0x1C
	public ushort buttons; //Field offset: 0x20
	private ushort displayIndex; //Field offset: 0x22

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

	public PenState WithButton(PenButton button, bool state = null) { }

}

