namespace System.Net;

public class FileWebResponse : WebResponse, T4, T
{
	private const int DefaultFileStreamBufferSize = null; //Field offset: 0x0
	private const string DefaultFileContentType = null; //Field offset: 0x0
	private bool m_closed; //Field offset: 0x1A
	private long m_contentLength; //Field offset: 0x20
	private FileAccess m_fileAccess; //Field offset: 0x28
	private WebHeaderCollection m_headers; //Field offset: 0x30
	private Stream m_stream; //Field offset: 0x38
	private Uri m_uri; //Field offset: 0x40

	public override long ContentLength
	{
		 get { } //Length: 24
	}

	public override string ContentType
	{
		 get { } //Length: 76
	}

	public override WebHeaderCollection Headers
	{
		 get { } //Length: 24
	}

	public override Uri ResponseUri
	{
		 get { } //Length: 24
	}

	public override bool SupportsHeaders
	{
		 get { } //Length: 8
	}

	internal FileWebResponse(FileWebRequest request, Uri uri, FileAccess access, bool asyncHint) { }

	[Obsolete("Serialization is obsoleted for this type. http://go.microsoft.com/fwlink/?linkid=14202")]
	protected FileWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	private void CheckDisposed() { }

	public override void Close() { }

	public override long get_ContentLength() { }

	public override string get_ContentType() { }

	public override WebHeaderCollection get_Headers() { }

	public override Uri get_ResponseUri() { }

	public override bool get_SupportsHeaders() { }

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override Stream GetResponseStream() { }

	private void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

