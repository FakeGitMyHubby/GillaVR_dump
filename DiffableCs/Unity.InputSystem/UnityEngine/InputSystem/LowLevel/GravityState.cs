namespace UnityEngine.InputSystem.LowLevel;

internal struct GravityState : <>c__37<TArg>
{
	[InputControl(displayName = "Gravity", processors = "CompensateDirection", noisy = True)]
	public Vector3 gravity; //Field offset: 0x0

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

