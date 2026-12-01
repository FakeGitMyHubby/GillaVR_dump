namespace System.Net;

internal abstract class WebConnectionStream : Stream
{
	protected bool closed; //Field offset: 0x28
	private bool disposed; //Field offset: 0x29
	private object locker; //Field offset: 0x30
	private int read_timeout; //Field offset: 0x38
	private int write_timeout; //Field offset: 0x3C
	internal bool IgnoreIOErrors; //Field offset: 0x40
	private readonly HttpWebRequest <Request>k__BackingField; //Field offset: 0x48
	private readonly WebConnection <Connection>k__BackingField; //Field offset: 0x50
	private readonly WebOperation <Operation>k__BackingField; //Field offset: 0x58

	public override bool CanSeek
	{
		 get { } //Length: 8
	}

	public override bool CanTimeout
	{
		 get { } //Length: 8
	}

	internal WebConnection Connection
	{
		 get { } //Length: 8
	}

	public override long Length
	{
		 get { } //Length: 76
	}

	internal WebOperation Operation
	{
		 get { } //Length: 8
	}

	public override long Position
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public override int ReadTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	internal HttpWebRequest Request
	{
		 get { } //Length: 8
	}

	internal ServicePoint ServicePoint
	{
		 get { } //Length: 24
	}

	public override int WriteTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	protected WebConnectionStream(WebConnection cnc, WebOperation operation) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cb, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cb, object state) { }

	public override void Close() { }

	protected abstract void Close_internal(ref bool disposed) { }

	public override int EndRead(IAsyncResult r) { }

	public override void EndWrite(IAsyncResult r) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	internal WebConnection get_Connection() { }

	public override long get_Length() { }

	internal WebOperation get_Operation() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	internal HttpWebRequest get_Request() { }

	internal ServicePoint get_ServicePoint() { }

	public override int get_WriteTimeout() { }

	protected Exception GetException(Exception e) { }

	internal void InternalClose() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override long Seek(long a, SeekOrigin b) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	public override void SetLength(long a) { }

	protected abstract bool TryReadFromBufferedContent(byte[] buffer, int offset, int count, out int result) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}

