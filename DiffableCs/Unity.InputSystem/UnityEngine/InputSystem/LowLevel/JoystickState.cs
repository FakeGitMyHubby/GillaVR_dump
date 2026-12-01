namespace UnityEngine.InputSystem.LowLevel;

internal struct JoystickState : IGrouping<TElement, TSource>
{
	public struct <idBuffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public int buttons; //Field offset: 0x0
	public Vector2 stick; //Field offset: 0x4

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

