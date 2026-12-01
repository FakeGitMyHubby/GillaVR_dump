namespace UnityEngine.InputSystem.LowLevel;

public struct InputDeviceCommand : IIndexable<T>
{
	internal const int kBaseCommandSize = null; //Field offset: 0x0
	public const int BaseCommandSize = null; //Field offset: 0x0
	public const long GenericFailure = null; //Field offset: 0x0
	public const long GenericSuccess = null; //Field offset: 0x0
	public FourCC type; //Field offset: 0x0
	public int sizeInBytes; //Field offset: 0x4

	public void* payloadPtr
	{
		 get { } //Length: 8
	}

	public int payloadSizeInBytes
	{
		 get { } //Length: 12
	}

	public FourCC typeStatic
	{
		 get { } //Length: 8
	}

	public InputDeviceCommand(FourCC type, int sizeInBytes = null) { }

	public static NativeArray<byte> AllocateNative(FourCC type, int payloadSize) { }

	public void* get_payloadPtr() { }

	public int get_payloadSizeInBytes() { }

	public FourCC get_typeStatic() { }

}

