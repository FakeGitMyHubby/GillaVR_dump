namespace UnityEngine.InputSystem.LowLevel;

public struct QueryKeyboardLayoutCommand : T16
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <nameBuffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	internal const int kMaxNameLength = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	[FixedBuffer(typeof(byte), 256)]
	public <nameBuffer>e__FixedBuffer nameBuffer; //Field offset: 0x8

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static QueryKeyboardLayoutCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

	public string ReadLayoutName() { }

	public void WriteLayoutName(string name) { }

}

