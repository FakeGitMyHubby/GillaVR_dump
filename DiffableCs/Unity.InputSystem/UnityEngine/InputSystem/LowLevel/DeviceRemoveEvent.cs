namespace UnityEngine.InputSystem.LowLevel;

public struct DeviceRemoveEvent : <>c__241<T>
{
	public const int Type = null; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0

	public FourCC typeStatic
	{
		 get { } //Length: 12
	}

	public static DeviceRemoveEvent Create(int deviceId, double time = null) { }

	public FourCC get_typeStatic() { }

	public InputEventPtr ToEventPtr() { }

}

