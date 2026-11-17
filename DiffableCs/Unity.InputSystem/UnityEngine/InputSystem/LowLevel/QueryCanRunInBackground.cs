namespace UnityEngine.InputSystem.LowLevel;

public struct QueryCanRunInBackground : TRet
{
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public bool canRunInBackground; //Field offset: 0x8

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static QueryCanRunInBackground Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

