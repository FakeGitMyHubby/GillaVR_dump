namespace Liv.Lck.Encoding;

internal struct LckEncodedPacketCallback
{
	[CompilerGenerated]
	private nint <CallbackObjectPtr>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private nint <CallbackFunctionPtr>k__BackingField; //Field offset: 0x8

	public nint CallbackFunctionPtr
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public nint CallbackObjectPtr
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsValid
	{
		 get { } //Length: 32
	}

	public LckEncodedPacketCallback(nint callbackObjectPtr, nint callbackFunctionPtr) { }

	[CompilerGenerated]
	[IsReadOnly]
	public nint get_CallbackFunctionPtr() { }

	[CompilerGenerated]
	[IsReadOnly]
	public nint get_CallbackObjectPtr() { }

	public bool get_IsValid() { }

	[CompilerGenerated]
	public void set_CallbackFunctionPtr(nint value) { }

	[CompilerGenerated]
	public void set_CallbackObjectPtr(nint value) { }

}

