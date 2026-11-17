namespace UnityEngine.InputSystem.LowLevel;

internal struct WarpMousePositionCommand : <>c<TSrcValue>
{
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public Vector2 warpPositionInPlayerDisplaySpace; //Field offset: 0x8

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static WarpMousePositionCommand Create(Vector2 position) { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

