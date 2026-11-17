namespace System.IO.Compression;

public class GZipStream : Stream
{
	private DeflateStream _deflateStream; //Field offset: 0x28

	public override bool CanRead
	{
		 get { } //Length: 24
	}

	public override bool CanSeek
	{
		 get { } //Length: 24
	}

	public override bool CanWrite
	{
		 get { } //Length: 24
	}

	public override long Length
	{
		 get { } //Length: 76
	}

	public override long Position
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public GZipStream(Stream stream, CompressionMode mode) { }

	public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen) { }

	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	private void CheckDeflateStream() { }

	public override void CopyTo(Stream destination, int bufferSize) { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] array, int offset, int count) { }

	public override int Read(Span<byte> buffer) { }

	public override Task<int> ReadAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	private static void ThrowStreamClosedException() { }

	public override void Write(byte[] array, int offset, int count) { }

	public override void Write(ReadOnlySpan<byte> buffer) { }

	public override Task WriteAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null) { }

}

