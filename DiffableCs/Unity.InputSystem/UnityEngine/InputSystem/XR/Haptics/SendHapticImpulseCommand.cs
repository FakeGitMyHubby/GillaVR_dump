namespace UnityEngine.InputSystem.XR.Haptics;

public struct SendHapticImpulseCommand : IEquatable<uint2>
{
	private const int kSize = null; //Field offset: 0x0
	private InputDeviceCommand baseCommand; //Field offset: 0x0
	private int channel; //Field offset: 0x8
	private float amplitude; //Field offset: 0xC
	private float duration; //Field offset: 0x10

	private static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static SendHapticImpulseCommand Create(int motorChannel, float motorAmplitude, float motorDuration) { }

	private static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

