namespace System.Net;

internal class DelegatedStream : Stream
{
	private readonly Stream _stream; //Field offset: 0x28
	private readonly NetworkStream _netStream; //Field offset: 0x30

	protected Stream BaseStream
	{
		 get { } //Length: 8
	}

	public override bool CanRead
	{
		 get { } //Length: 28
	}

	public override bool CanSeek
	{
		 get { } //Length: 28
	}

	public override bool CanWrite
	{
		 get { } //Length: 28
	}

	public override long Length
	{
		 get { } //Length: 124
	}

	public override long Position
	{
		 get { } //Length: 124
		 set { } //Length: 148
	}

	protected DelegatedStream(Stream stream) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override void Close() { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	protected Stream get_BaseStream() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

