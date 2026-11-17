namespace UnityEngine.InputSystem.LowLevel;

public struct InputStateBlock
{
	public const uint InvalidOffset = null; //Field offset: 0x0
	internal const int kFormatPose = null; //Field offset: 0x0
	internal const int kFormatQuaternion = null; //Field offset: 0x0
	internal const int kFormatVector3 = null; //Field offset: 0x0
	internal const int kFormatVector2 = null; //Field offset: 0x0
	internal const int kFormatDouble = null; //Field offset: 0x0
	internal const int kFormatFloat = null; //Field offset: 0x0
	internal const int kFormatULong = null; //Field offset: 0x0
	internal const int kFormatSByte = null; //Field offset: 0x0
	internal const int kFormatByte = null; //Field offset: 0x0
	internal const int kFormatUShort = null; //Field offset: 0x0
	internal const int kFormatShort = null; //Field offset: 0x0
	internal const int kFormatLong = null; //Field offset: 0x0
	internal const int kFormatUInt = null; //Field offset: 0x0
	internal const int kFormatBit = null; //Field offset: 0x0
	internal const int kFormatSBit = null; //Field offset: 0x0
	public static readonly FourCC FormatInvalid; //Field offset: 0x0
	public const uint AutomaticOffset = null; //Field offset: 0x0
	internal const int kFormatInvalid = null; //Field offset: 0x0
	internal const int kFormatInt = null; //Field offset: 0x0
	public static readonly FourCC FormatBit; //Field offset: 0x4
	public static readonly FourCC FormatSBit; //Field offset: 0x8
	public static readonly FourCC FormatInt; //Field offset: 0xC
	public static readonly FourCC FormatUInt; //Field offset: 0x10
	public static readonly FourCC FormatShort; //Field offset: 0x14
	public static readonly FourCC FormatUShort; //Field offset: 0x18
	public static readonly FourCC FormatByte; //Field offset: 0x1C
	public static readonly FourCC FormatSByte; //Field offset: 0x20
	public static readonly FourCC FormatLong; //Field offset: 0x24
	public static readonly FourCC FormatULong; //Field offset: 0x28
	public static readonly FourCC FormatFloat; //Field offset: 0x2C
	public static readonly FourCC FormatDouble; //Field offset: 0x30
	public static readonly FourCC FormatVector2; //Field offset: 0x34
	public static readonly FourCC FormatVector3; //Field offset: 0x38
	public static readonly FourCC FormatQuaternion; //Field offset: 0x3C
	public static readonly FourCC FormatVector2Short; //Field offset: 0x40
	public static readonly FourCC FormatVector3Short; //Field offset: 0x44
	public static readonly FourCC FormatVector2Byte; //Field offset: 0x48
	public static readonly FourCC FormatVector3Byte; //Field offset: 0x4C
	public static readonly FourCC FormatPose; //Field offset: 0x50
	[CompilerGenerated]
	private FourCC <format>k__BackingField; //Field offset: 0x0
	internal uint m_ByteOffset; //Field offset: 0x4
	[CompilerGenerated]
	private uint <bitOffset>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <sizeInBits>k__BackingField; //Field offset: 0xC

	internal uint alignedSizeInBytes
	{
		 get { } //Length: 92
	}

	public uint bitOffset
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint byteOffset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal uint effectiveBitOffset
	{
		 get { } //Length: 88
	}

	internal uint effectiveByteOffset
	{
		 get { } //Length: 88
	}

	public FourCC format
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint sizeInBits
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static InputStateBlock() { }

	public void CopyToFrom(void* toStatePtr, void* fromStatePtr) { }

	internal PrimitiveValue FloatToPrimitiveValue(float value) { }

	internal uint get_alignedSizeInBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_bitOffset() { }

	public uint get_byteOffset() { }

	internal uint get_effectiveBitOffset() { }

	internal uint get_effectiveByteOffset() { }

	[CompilerGenerated]
	[IsReadOnly]
	public FourCC get_format() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_sizeInBits() { }

	public static FourCC GetPrimitiveFormatFromType(Type type) { }

	public static int GetSizeOfPrimitiveFormatInBits(FourCC type) { }

	public double ReadDouble(void* statePtr) { }

	public float ReadFloat(void* statePtr) { }

	public int ReadInt(void* statePtr) { }

	[CompilerGenerated]
	public void set_bitOffset(uint value) { }

	public void set_byteOffset(uint value) { }

	[CompilerGenerated]
	public void set_format(FourCC value) { }

	[CompilerGenerated]
	public void set_sizeInBits(uint value) { }

	public void Write(void* statePtr, PrimitiveValue value) { }

	public void WriteDouble(void* statePtr, double value) { }

	public void WriteFloat(void* statePtr, float value) { }

	public void WriteInt(void* statePtr, int value) { }

}

