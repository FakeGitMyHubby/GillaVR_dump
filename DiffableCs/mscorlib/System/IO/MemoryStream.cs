namespace System.IO;

public class MemoryStream : Stream
{
	private byte[] _buffer; //Field offset: 0x28
	private int _origin; //Field offset: 0x30
	private int _position; //Field offset: 0x34
	private int _length; //Field offset: 0x38
	private int _capacity; //Field offset: 0x3C
	private bool _expandable; //Field offset: 0x40
	private bool _writable; //Field offset: 0x41
	private bool _exposable; //Field offset: 0x42
	private bool _isOpen; //Field offset: 0x43
	private Task<int> _lastReadTask; //Field offset: 0x48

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

	public virtual int Capacity
	{
		 get { } //Length: 32
		 set { } //Length: 396
	}

	public override long Length
	{
		 get { } //Length: 36
	}

	public override long Position
	{
		 get { } //Length: 32
		 set { } //Length: 196
	}

	public MemoryStream() { }

	public MemoryStream(int capacity) { }

	public MemoryStream(byte[] buffer) { }

	public MemoryStream(byte[] buffer, bool writable) { }

	public MemoryStream(byte[] buffer, int index, int count) { }

	public MemoryStream(byte[] buffer, int index, int count, bool writable, bool publiclyVisible) { }

	public override void CopyTo(Stream destination, int bufferSize) { }

	protected override void Dispose(bool disposing) { }

	private bool EnsureCapacity(int value) { }

	private void EnsureNotClosed() { }

	private void EnsureWriteable() { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public virtual int get_Capacity() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public virtual byte[] GetBuffer() { }

	internal int InternalEmulateRead(int count) { }

	internal byte[] InternalGetBuffer() { }

	internal int InternalGetPosition() { }

	internal int InternalReadInt32() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int Read(Span<byte> buffer) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin loc) { }

	public virtual void set_Capacity(int value) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public virtual byte[] ToArray() { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void Write(ReadOnlySpan<byte> buffer) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null) { }

	public override void WriteByte(byte value) { }

}

