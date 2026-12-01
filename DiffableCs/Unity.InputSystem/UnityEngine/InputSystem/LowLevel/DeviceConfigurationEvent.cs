namespace UnityEngine.InputSystem.LowLevel;

public struct DeviceConfigurationEvent : IIndexable<byte>
{
	public const int Type = null; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0

	public FourCC typeStatic
	{
		 get { } //Length: 12
	}

	public static DeviceConfigurationEvent Create(int deviceId, double time) { }

	public FourCC get_typeStatic() { }

	public InputEventPtr ToEventPtr() { }

}

