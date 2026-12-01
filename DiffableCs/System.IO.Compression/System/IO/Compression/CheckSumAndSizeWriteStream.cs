namespace System.IO.Compression;

internal sealed class CheckSumAndSizeWriteStream : Stream
{
	private readonly Stream _baseStream; //Field offset: 0x28
	private readonly Stream _baseBaseStream; //Field offset: 0x30
	private long _position; //Field offset: 0x38
	private uint _checksum; //Field offset: 0x40
	private readonly bool _leaveOpenOnClose; //Field offset: 0x44
	private bool _canWrite; //Field offset: 0x45
	private bool _isDisposed; //Field offset: 0x46
	private bool _everWritten; //Field offset: 0x47
	private long _initialPosition; //Field offset: 0x48
	private readonly ZipArchiveEntry _zipArchiveEntry; //Field offset: 0x50
	private readonly EventHandler _onClose; //Field offset: 0x58
	private readonly Action<long, long, uint, Stream, ZipArchiveEntry, EventHandler> _saveCrcAndSizes; //Field offset: 0x60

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
		 get { } //Length: 80
	}

	public override long Position
	{
		 get { } //Length: 24
		 set { } //Length: 80
	}

	public CheckSumAndSizeWriteStream(Stream baseStream, Stream baseBaseStream, bool leaveOpenOnClose, ZipArchiveEntry entry, EventHandler onClose, Action<long, long, uint, Stream, ZipArchiveEntry, EventHandler> saveCrcAndSizes) { }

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

	private void ThrowIfDisposed() { }

	public override void Write(byte[] buffer, int offset, int count) { }

}

