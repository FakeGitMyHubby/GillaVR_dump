namespace Oculus.Platform;

internal class ErrorInfo
{
	private bool <IsGraphApiError>k__BackingField; //Field offset: 0x10
	private int <HttpCode>k__BackingField; //Field offset: 0x14
	private string <Message>k__BackingField; //Field offset: 0x18
	private string <Type>k__BackingField; //Field offset: 0x20
	private int <Code>k__BackingField; //Field offset: 0x28
	private int <ErrorSubcode>k__BackingField; //Field offset: 0x2C
	private bool <IsTransient>k__BackingField; //Field offset: 0x30
	private string <ErrorUserTitle>k__BackingField; //Field offset: 0x38
	private string <ErrorUserMsg>k__BackingField; //Field offset: 0x40
	private string <FbtraceId>k__BackingField; //Field offset: 0x48

	public int Code
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int ErrorSubcode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ErrorUserMsg
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ErrorUserTitle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string FbtraceId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int HttpCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsGraphApiError
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsTransient
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Message
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ErrorInfo() { }

	public int get_Code() { }

	public int get_ErrorSubcode() { }

	public string get_ErrorUserMsg() { }

	public string get_ErrorUserTitle() { }

	public string get_FbtraceId() { }

	public int get_HttpCode() { }

	public bool get_IsGraphApiError() { }

	public bool get_IsTransient() { }

	public string get_Message() { }

	public string get_Type() { }

	public void set_Code(int value) { }

	public void set_ErrorSubcode(int value) { }

	public void set_ErrorUserMsg(string value) { }

	public void set_ErrorUserTitle(string value) { }

	public void set_FbtraceId(string value) { }

	public void set_HttpCode(int value) { }

	public void set_IsGraphApiError(bool value) { }

	public void set_IsTransient(bool value) { }

	public void set_Message(string value) { }

	public void set_Type(string value) { }

}

