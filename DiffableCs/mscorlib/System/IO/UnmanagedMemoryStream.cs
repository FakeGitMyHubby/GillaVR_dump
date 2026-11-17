namespace System.IO;

public class UnmanagedMemoryStream : Stream
{
	private SafeBuffer _buffer; //Field offset: 0x28
	private byte* _mem; //Field offset: 0x30
	private long _length; //Field offset: 0x38
	private long _capacity; //Field offset: 0x40
	private long _position; //Field offset: 0x48
	private long _offset; //Field offset: 0x50
	private FileAccess _access; //Field offset: 0x58
	internal bool _isOpen; //Field offset: 0x5C
	private Task<int> _lastReadTask; //Field offset: 0x60

	public override bool CanRead
	{
		 get { } //Length: 28
	}

	public override bool CanSeek
	{
		 get { } //Length: 8
	}

	public override bool CanWrite
	{
		 get { } //Length: 28
	}

	public override long Length
	{
		 get { } //Length: 28
	}

	public override long Position
	{
		 get { } //Length: 76
		 set { } //Length: 168
	}

	[CLSCompliant(False)]
	public byte* PositionPointer
	{
		 get { } //Length: 184
	}

	protected UnmanagedMemoryStream() { }

	[CLSCompliant(False)]
	public UnmanagedMemoryStream(byte* pointer, long length) { }

	[CLSCompliant(False)]
	public UnmanagedMemoryStream(byte* pointer, long length, long capacity, FileAccess access) { }

	protected override void Dispose(bool disposing) { }

	private void EnsureNotClosed() { }

	private void EnsureReadable() { }

	private void EnsureWriteable() { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public byte* get_PositionPointer() { }

	[CLSCompliant(False)]
	protected void Initialize(byte* pointer, long length, long capacity, FileAccess access) { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int Read(Span<byte> buffer) { }

	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override int ReadByte() { }

	internal int ReadCore(Span<byte> buffer) { }

	public override long Seek(long offset, SeekOrigin loc) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void Write(ReadOnlySpan<byte> buffer) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null) { }

	public override void WriteByte(byte value) { }

	internal void WriteCore(ReadOnlySpan<byte> buffer) { }

}

