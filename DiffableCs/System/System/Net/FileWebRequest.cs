namespace System.Net;

public class FileWebRequest : WebRequest, T
{
	private static WaitCallback s_GetRequestStreamCallback; //Field offset: 0x0
	private static WaitCallback s_GetResponseCallback; //Field offset: 0x8
	private string m_connectionGroupName; //Field offset: 0x38
	private long m_contentLength; //Field offset: 0x40
	private ICredentials m_credentials; //Field offset: 0x48
	private FileAccess m_fileAccess; //Field offset: 0x50
	private WebHeaderCollection m_headers; //Field offset: 0x58
	private string m_method; //Field offset: 0x60
	private bool m_preauthenticate; //Field offset: 0x68
	private IWebProxy m_proxy; //Field offset: 0x70
	private ManualResetEvent m_readerEvent; //Field offset: 0x78
	private bool m_readPending; //Field offset: 0x80
	private WebResponse m_response; //Field offset: 0x88
	private Stream m_stream; //Field offset: 0x90
	private bool m_syncHint; //Field offset: 0x98
	private int m_timeout; //Field offset: 0x9C
	private Uri m_uri; //Field offset: 0xA0
	private bool m_writePending; //Field offset: 0xA8
	private bool m_writing; //Field offset: 0xA9
	private LazyAsyncResult m_WriteAResult; //Field offset: 0xB0
	private LazyAsyncResult m_ReadAResult; //Field offset: 0xB8
	private int m_Aborted; //Field offset: 0xC0

	internal bool Aborted
	{
		 get { } //Length: 16
	}

	public override string ConnectionGroupName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override long ContentLength
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	public override string ContentType
	{
		 get { } //Length: 84
		 set { } //Length: 92
	}

	public override ICredentials Credentials
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override WebHeaderCollection Headers
	{
		 get { } //Length: 8
	}

	public override string Method
	{
		 get { } //Length: 8
		 set { } //Length: 220
	}

	public override bool PreAuthenticate
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public override IWebProxy Proxy
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override Uri RequestUri
	{
		 get { } //Length: 8
	}

	public override int Timeout
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public override bool UseDefaultCredentials
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	private static FileWebRequest() { }

	internal FileWebRequest(Uri uri) { }

	[Obsolete("Serialization is obsoleted for this type. http://go.microsoft.com/fwlink/?linkid=14202")]
	protected FileWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override void Abort() { }

	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	private bool CanGetRequestStream() { }

	public override Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	public override WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	internal bool get_Aborted() { }

	public override string get_ConnectionGroupName() { }

	public override long get_ContentLength() { }

	public override string get_ContentType() { }

	public override ICredentials get_Credentials() { }

	public override WebHeaderCollection get_Headers() { }

	public override string get_Method() { }

	public override bool get_PreAuthenticate() { }

	public override IWebProxy get_Proxy() { }

	public override Uri get_RequestUri() { }

	public override int get_Timeout() { }

	public override bool get_UseDefaultCredentials() { }

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override Stream GetRequestStream() { }

	private static void GetRequestStreamCallback(object state) { }

	public override WebResponse GetResponse() { }

	private static void GetResponseCallback(object state) { }

	public override void set_ConnectionGroupName(string value) { }

	public override void set_ContentLength(long value) { }

	public override void set_ContentType(string value) { }

	public override void set_Credentials(ICredentials value) { }

	public override void set_Method(string value) { }

	public override void set_PreAuthenticate(bool value) { }

	public override void set_Proxy(IWebProxy value) { }

	public override void set_Timeout(int value) { }

	public override void set_UseDefaultCredentials(bool value) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal void UnblockReader() { }

}

