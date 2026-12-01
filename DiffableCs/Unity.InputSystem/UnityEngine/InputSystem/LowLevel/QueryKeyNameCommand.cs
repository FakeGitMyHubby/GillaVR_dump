namespace UnityEngine.InputSystem.LowLevel;

public struct QueryKeyNameCommand : IEventWithResult<LckResult<RenderTexture>>
{
	public enum Result : int
	{
		SuccessfullyInitiated = null,
		ErrorNotSupported = null,
		ErrorAlreadyInProgress = null,
	}

	internal const int kMaxNameLength = null; //Field offset: 0x0
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public int scanOrKeyCode; //Field offset: 0x8
	public <nameBuffer>e__FixedBuffer nameBuffer; //Field offset: 0xC

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static QueryKeyNameCommand Create(Key key) { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

	public string ReadKeyName() { }

}

