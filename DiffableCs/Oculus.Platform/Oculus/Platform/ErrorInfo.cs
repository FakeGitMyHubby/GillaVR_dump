namespace Oculus.Platform;

[Preserve]
internal class ErrorInfo
{
	[CompilerGenerated]
	private bool <IsGraphApiError>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <HttpCode>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Code>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <ErrorSubcode>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IsTransient>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <ErrorUserTitle>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <ErrorUserMsg>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <FbtraceId>k__BackingField; //Field offset: 0x48

	[JsonProperty("code")]
	[Preserve]
	public int Code
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("error_subcode")]
	[Preserve]
	public int ErrorSubcode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("error_user_msg")]
	[Preserve]
	public string ErrorUserMsg
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("error_user_title")]
	[Preserve]
	public string ErrorUserTitle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("fbtrace_id")]
	[Preserve]
	public string FbtraceId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("http_code")]
	[Preserve]
	public int HttpCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_graph_api_error")]
	[Preserve]
	public bool IsGraphApiError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_transient")]
	[Preserve]
	public bool IsTransient
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("message")]
	[Preserve]
	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("type")]
	[Preserve]
	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ErrorInfo() { }

	[CompilerGenerated]
	public int get_Code() { }

	[CompilerGenerated]
	public int get_ErrorSubcode() { }

	[CompilerGenerated]
	public string get_ErrorUserMsg() { }

	[CompilerGenerated]
	public string get_ErrorUserTitle() { }

	[CompilerGenerated]
	public string get_FbtraceId() { }

	[CompilerGenerated]
	public int get_HttpCode() { }

	[CompilerGenerated]
	public bool get_IsGraphApiError() { }

	[CompilerGenerated]
	public bool get_IsTransient() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public string get_Type() { }

	[CompilerGenerated]
	public void set_Code(int value) { }

	[CompilerGenerated]
	public void set_ErrorSubcode(int value) { }

	[CompilerGenerated]
	public void set_ErrorUserMsg(string value) { }

	[CompilerGenerated]
	public void set_ErrorUserTitle(string value) { }

	[CompilerGenerated]
	public void set_FbtraceId(string value) { }

	[CompilerGenerated]
	public void set_HttpCode(int value) { }

	[CompilerGenerated]
	public void set_IsGraphApiError(bool value) { }

	[CompilerGenerated]
	public void set_IsTransient(bool value) { }

	[CompilerGenerated]
	public void set_Message(string value) { }

	[CompilerGenerated]
	public void set_Type(string value) { }

}

