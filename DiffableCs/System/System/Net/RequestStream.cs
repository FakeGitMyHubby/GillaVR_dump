namespace System.Net;

internal class RequestStream : Stream
{
	private byte[] buffer; //Field offset: 0x28
	private int offset; //Field offset: 0x30
	private int length; //Field offset: 0x34
	private long remaining_body; //Field offset: 0x38
	private bool disposed; //Field offset: 0x40
	private Stream stream; //Field offset: 0x48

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

	internal RequestStream(Stream stream, byte[] buffer, int offset, int length) { }

	internal RequestStream(Stream stream, byte[] buffer, int offset, int length, long contentlength) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cback, object state) { }

	public override void Close() { }

	public override int EndRead(IAsyncResult ares) { }

	public override void EndWrite(IAsyncResult async_result) { }

	private int FillFromBuffer(byte[] buffer, int off, int count) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(out byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}

