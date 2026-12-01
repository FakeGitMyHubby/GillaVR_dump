namespace System.IO.Compression;

internal sealed class PositionPreservingWriteOnlyStreamWrapper : Stream
{
	private readonly Stream _stream; //Field offset: 0x28
	private long _position; //Field offset: 0x30

	public override bool CanRead
	{
		 get { } //Length: 8
	}

	public override bool CanSeek
	{
		 get { } //Length: 8
	}

	public override bool CanTimeout
	{
		 get { } //Length: 28
	}

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	public override long Length
	{
		 get { } //Length: 76
	}

	public override long Position
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public override int ReadTimeout
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override int WriteTimeout
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public PositionPreservingWriteOnlyStreamWrapper(Stream stream) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	public override int get_WriteTimeout() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override void WriteByte(byte value) { }

}

