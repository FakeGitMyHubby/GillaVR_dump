namespace System.Data.SqlTypes;

internal sealed class SqlXmlStreamWrapper : Stream
{
	private Stream _stream; //Field offset: 0x28
	private long _lPosition; //Field offset: 0x30
	private bool _isClosed; //Field offset: 0x38

	public override bool CanRead
	{
		 get { } //Length: 56
	}

	public override bool CanSeek
	{
		 get { } //Length: 56
	}

	public override bool CanWrite
	{
		 get { } //Length: 56
	}

	public override long Length
	{
		 get { } //Length: 108
	}

	public override long Position
	{
		 get { } //Length: 92
		 set { } //Length: 212
	}

	internal SqlXmlStreamWrapper(Stream stream) { }

	protected override void Dispose(bool disposing) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	private bool IsStreamClosed() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	private void ThrowIfStreamCannotRead(string method) { }

	private void ThrowIfStreamCannotSeek(string method) { }

	private void ThrowIfStreamCannotWrite(string method) { }

	private void ThrowIfStreamClosed(string method) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void WriteByte(byte value) { }

}

