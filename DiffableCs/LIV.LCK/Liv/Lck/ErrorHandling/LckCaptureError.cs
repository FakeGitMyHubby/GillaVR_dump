namespace Liv.Lck.ErrorHandling;

internal struct LckCaptureError
{
	private CaptureErrorType <Type>k__BackingField; //Field offset: 0x0
	private string <Message>k__BackingField; //Field offset: 0x8

	public string Message
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public CaptureErrorType Type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LckCaptureError(CaptureErrorType type, string message) { }

	public string get_Message() { }

	public CaptureErrorType get_Type() { }

	public void set_Message(string value) { }

	public void set_Type(CaptureErrorType value) { }

}

