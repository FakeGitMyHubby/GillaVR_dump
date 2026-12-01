namespace UnityEngine.InputSystem.LowLevel;

public struct RequestSyncCommand : IGrouping<TKey, TElement>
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

	public static RequestSyncCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

