namespace UnityEngine.InputSystem.LowLevel;

public struct SetSamplingFrequencyCommand : IGrouping<TKey, TElement>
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

	public static SetSamplingFrequencyCommand Create(float frequency) { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

