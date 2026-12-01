namespace UnityEngine.InputSystem.LowLevel;

public struct DisableDeviceCommand : IIndexable<T>
{
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static DisableDeviceCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

