namespace Liv.Lck.ErrorHandling;

internal struct LckCaptureError
{
	[CompilerGenerated]
	private CaptureErrorType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x8

	public string Message
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CaptureErrorType Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LckCaptureError(CaptureErrorType type, string message) { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Message() { }

	[CompilerGenerated]
	[IsReadOnly]
	public CaptureErrorType get_Type() { }

	[CompilerGenerated]
	public void set_Message(string value) { }

	[CompilerGenerated]
	public void set_Type(CaptureErrorType value) { }

}

