namespace System.IO;

internal sealed class ChunkedMemoryStream : Stream
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public int index; //Field offset: 0x0
		public object[] objects; //Field offset: 0x0

		public <>c__DisplayClass53_0() { }

		internal bool <System.Collections.ICollection.CopyTo>b__0(Node<T> node) { }

	}

	private MemoryChunk _headChunk; //Field offset: 0x28
	private MemoryChunk _currentChunk; //Field offset: 0x30
	private int _totalLength; //Field offset: 0x38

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
		 get { } //Length: 8
	}

	public override long Position
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	internal ChunkedMemoryStream() { }

	private void AppendChunk(long count) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public byte[] ToArray() { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

