namespace UnityEngine.InputSystem.XR.Haptics;

public struct GetHapticCapabilitiesCommand : IEquatable<quaternion>
{
	private const int kSize = null; //Field offset: 0x0
	private InputDeviceCommand baseCommand; //Field offset: 0x0
	public uint numChannels; //Field offset: 0x8
	public bool supportsImpulse; //Field offset: 0xC
	public bool supportsBuffer; //Field offset: 0xD
	public uint frequencyHz; //Field offset: 0x10
	public uint maxBufferSize; //Field offset: 0x14
	public uint optimalBufferSize; //Field offset: 0x18

	public HapticCapabilities capabilities
	{
		 get { } //Length: 40
	}

	private static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static GetHapticCapabilitiesCommand Create() { }

	public HapticCapabilities get_capabilities() { }

	private static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

