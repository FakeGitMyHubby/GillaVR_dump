namespace UnityEngine.InputSystem.LowLevel;

internal struct DualMotorRumbleCommand : <>c<TResult>
{
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public float lowFrequencyMotorSpeed; //Field offset: 0x8
	public float highFrequencyMotorSpeed; //Field offset: 0xC

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static DualMotorRumbleCommand Create(float lowFrequency, float highFrequency) { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

