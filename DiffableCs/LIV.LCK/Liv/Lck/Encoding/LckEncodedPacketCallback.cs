namespace Liv.Lck.Encoding;

internal struct LckEncodedPacketCallback
{
	private nint <CallbackObjectPtr>k__BackingField; //Field offset: 0x0
	private nint <CallbackFunctionPtr>k__BackingField; //Field offset: 0x8

	public nint CallbackFunctionPtr
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public nint CallbackObjectPtr
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsValid
	{
		 get { } //Length: 32
	}

	public LckEncodedPacketCallback(nint callbackObjectPtr, nint callbackFunctionPtr) { }

	public nint get_CallbackFunctionPtr() { }

	public nint get_CallbackObjectPtr() { }

	public bool get_IsValid() { }

	public void set_CallbackFunctionPtr(nint value) { }

	public void set_CallbackObjectPtr(nint value) { }

}

