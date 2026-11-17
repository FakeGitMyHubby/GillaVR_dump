namespace UnityEngine.InputSystem.LowLevel;

public struct QueryPairedUserAccountCommand : T
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <idBuffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <nameBuffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[Flags]
	public enum Result : long
	{
		DevicePairedToUserAccount = null,
		UserAccountSelectionInProgress = null,
		UserAccountSelectionComplete = null,
		UserAccountSelectionCanceled = null,
	}

	internal const int kMaxNameLength = null; //Field offset: 0x0
	internal const int kMaxIdLength = null; //Field offset: 0x0
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public ulong handle; //Field offset: 0x8
	[FixedBuffer(typeof(byte), 512)]
	internal <nameBuffer>e__FixedBuffer nameBuffer; //Field offset: 0x10
	[FixedBuffer(typeof(byte), 512)]
	internal <idBuffer>e__FixedBuffer idBuffer; //Field offset: 0x210

	public string id
	{
		 get { } //Length: 16
		 set { } //Length: 268
	}

	public string name
	{
		 get { } //Length: 16
		 set { } //Length: 268
	}

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static QueryPairedUserAccountCommand Create() { }

	public string get_id() { }

	public string get_name() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

	public void set_id(string value) { }

	public void set_name(string value) { }

}

