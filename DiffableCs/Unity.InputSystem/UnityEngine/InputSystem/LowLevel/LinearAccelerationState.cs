namespace UnityEngine.InputSystem.LowLevel;

internal struct LinearAccelerationState : T
{
	public Vector3 acceleration; //Field offset: 0x0

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC kFormat
	{
		 get { } //Length: 48
	}

	public FourCC get_format() { }

	public static FourCC get_kFormat() { }

}

