namespace UnityEngine.InputSystem.LowLevel;

internal struct QueryUserIdCommand : T
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <nameBuffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public const int kMaxIdLength = null; //Field offset: 0x0
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	[FixedBuffer(typeof(byte), 512)]
	public <idBuffer>e__FixedBuffer idBuffer; //Field offset: 0x8

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static QueryUserIdCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

	public string ReadId() { }

}

