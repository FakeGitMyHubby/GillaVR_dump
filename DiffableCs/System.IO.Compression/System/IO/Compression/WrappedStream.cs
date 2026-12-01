namespace System.IO.Compression;

internal sealed class WrappedStream : Stream
{
	private readonly Stream _baseStream; //Field offset: 0x28
	private readonly bool _closeBaseStream; //Field offset: 0x30
	private readonly Action<ZipArchiveEntry> _onClosed; //Field offset: 0x38
	private readonly ZipArchiveEntry _zipArchiveEntry; //Field offset: 0x40
	private bool _isDisposed; //Field offset: 0x48

	public override bool CanRead
	{
		 get { } //Length: 44
	}

	public override bool CanSeek
	{
		 get { } //Length: 44
	}

	public override bool CanWrite
	{
		 get { } //Length: 44
	}

	public override long Length
	{
		 get { } //Length: 40
	}

	public override long Position
	{
		 get { } //Length: 40
		 set { } //Length: 68
	}

	internal WrappedStream(Stream baseStream, bool closeBaseStream) { }

	private WrappedStream(Stream baseStream, bool closeBaseStream, ZipArchiveEntry entry, Action<ZipArchiveEntry> onClosed) { }

	internal WrappedStream(Stream baseStream, ZipArchiveEntry entry, Action<ZipArchiveEntry> onClosed) { }

	protected override void Dispose(bool disposing) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	private void ThrowIfCantRead() { }

	private void ThrowIfCantSeek() { }

	private void ThrowIfCantWrite() { }

	private void ThrowIfDisposed() { }

	public override void Write(byte[] buffer, int offset, int count) { }

}

