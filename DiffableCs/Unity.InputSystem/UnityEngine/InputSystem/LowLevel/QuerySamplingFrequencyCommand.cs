namespace UnityEngine.InputSystem.LowLevel;

internal struct QuerySamplingFrequencyCommand : <>c<T>
{
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public float frequency; //Field offset: 0x8

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static QuerySamplingFrequencyCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

