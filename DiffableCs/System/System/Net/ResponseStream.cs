namespace System.Net;

internal class ResponseStream : Stream
{
	private static byte[] crlf; //Field offset: 0x0
	private HttpListenerResponse response; //Field offset: 0x28
	private bool ignore_errors; //Field offset: 0x30
	private bool disposed; //Field offset: 0x31
	private bool trailer_sent; //Field offset: 0x32
	private Stream stream; //Field offset: 0x38

	public override bool CanRead
	{
		 get { } //Length: 8
	}

	public override bool CanSeek
	{
		 get { } //Length: 8
	}

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	public override long Length
	{
		 get { } //Length: 56
	}

	public override long Position
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	private static ResponseStream() { }

	internal ResponseStream(Stream stream, HttpListenerResponse response, bool ignore_errors) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cback, object state) { }

	public override void Close() { }

	public override int EndRead(IAsyncResult ares) { }

	public override void EndWrite(IAsyncResult ares) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	private static byte[] GetChunkSizeBytes(int size, bool final) { }

	private MemoryStream GetHeaders(bool closing) { }

	internal void InternalWrite(byte[] buffer, int offset, int count) { }

	public override int Read(out byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}

