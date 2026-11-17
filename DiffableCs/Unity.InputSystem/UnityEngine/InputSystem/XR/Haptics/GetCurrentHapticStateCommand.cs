namespace UnityEngine.InputSystem.XR.Haptics;

public struct GetCurrentHapticStateCommand : T12
{
	private const int kSize = null; //Field offset: 0x0
	private InputDeviceCommand baseCommand; //Field offset: 0x0
	public uint samplesQueued; //Field offset: 0x8
	public uint samplesAvailable; //Field offset: 0xC

	public HapticState currentState
	{
		 get { } //Length: 8
	}

	private static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static GetCurrentHapticStateCommand Create() { }

	public HapticState get_currentState() { }

	private static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

