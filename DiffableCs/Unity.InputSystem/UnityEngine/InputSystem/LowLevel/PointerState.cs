namespace UnityEngine.InputSystem.LowLevel;

internal struct PointerState : IIndexable<T>
{
	private uint pointerId; //Field offset: 0x0
	public Vector2 position; //Field offset: 0x4
	public Vector2 delta; //Field offset: 0xC
	public float pressure; //Field offset: 0x14
	public Vector2 radius; //Field offset: 0x18
	public ushort buttons; //Field offset: 0x20
	public ushort displayIndex; //Field offset: 0x22

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC kFormat
	{
		 get { } //Length: 48
	}

	public FourCC get_format() { }

	public static FourCC get_kFormat() { }

}

