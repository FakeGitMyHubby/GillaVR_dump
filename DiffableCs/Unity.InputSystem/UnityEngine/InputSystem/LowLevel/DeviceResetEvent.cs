namespace UnityEngine.InputSystem.LowLevel;

public struct DeviceResetEvent : IIndexable<long>
{
	public const int Type = null; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0
	public bool hardReset; //Field offset: 0x8

	public FourCC typeStatic
	{
		 get { } //Length: 12
	}

	public static DeviceResetEvent Create(int deviceId, bool hardReset = null, double time = null) { }

	public FourCC get_typeStatic() { }

}

