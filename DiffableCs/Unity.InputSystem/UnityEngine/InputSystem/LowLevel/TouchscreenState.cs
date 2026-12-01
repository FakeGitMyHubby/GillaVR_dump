namespace UnityEngine.InputSystem.LowLevel;

internal struct TouchscreenState : T
{
	public struct <keys>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public struct <primaryTouchData>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public const int MaxTouches = null; //Field offset: 0x0
	internal const int kTouchDataOffset = null; //Field offset: 0x0
	public <primaryTouchData>e__FixedBuffer primaryTouchData; //Field offset: 0x0
	public <touchData>e__FixedBuffer touchData; //Field offset: 0x38

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC Format
	{
		 get { } //Length: 48
	}

	public TouchState* primaryTouch
	{
		 get { } //Length: 4
	}

	public TouchState* touches
	{
		 get { } //Length: 8
	}

	public FourCC get_format() { }

	public static FourCC get_Format() { }

	public TouchState* get_primaryTouch() { }

	public TouchState* get_touches() { }

}

