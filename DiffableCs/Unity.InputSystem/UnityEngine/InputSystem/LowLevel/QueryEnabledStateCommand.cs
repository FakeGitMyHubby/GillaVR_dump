namespace UnityEngine.InputSystem.LowLevel;

public struct QueryEnabledStateCommand : T16
{
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public bool isEnabled; //Field offset: 0x8

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static QueryEnabledStateCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

