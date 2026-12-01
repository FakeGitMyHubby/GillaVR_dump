namespace System.IO.Compression;

public class DeflateStream : Stream
{
	private sealed class MemoryChunk
	{
		internal readonly byte[] _buffer; //Field offset: 0x10
		internal int _freeOffset; //Field offset: 0x18
		internal MemoryChunk _next; //Field offset: 0x20

		internal MemoryChunk(int bufferSize) { }

	}

	private delegate ReadMethod
	{

		public ReadMethod(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(byte[] array, int offset, int count, AsyncCallback callback, object object) { }

		public virtual int EndInvoke(IAsyncResult result) { }

		public virtual int Invoke(byte[] array, int offset, int count) { }

	}

	private Stream base_stream; //Field offset: 0x28
	private CompressionMode mode; //Field offset: 0x30
	private bool leaveOpen; //Field offset: 0x34
	private bool disposed; //Field offset: 0x35
	private DeflateStreamNative native; //Field offset: 0x38

	public override bool CanRead
	{
		 get { } //Length: 52
	}

	public override bool CanSeek
	{
		 get { } //Length: 8
	}

	public override bool CanWrite
	{
		 get { } //Length: 56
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

	public DeflateStream(Stream stream, CompressionMode mode) { }

	public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen) { }

	internal DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen, int windowsBits) { }

	internal DeflateStream(Stream compressedStream, CompressionMode mode, bool leaveOpen, bool gzip) { }

	public DeflateStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen) { }

	internal DeflateStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen, bool gzip) { }

	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	protected override void Finalize() { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] array, int offset, int count) { }

	internal ValueTask<int> ReadAsyncMemory(Memory<byte> destination, CancellationToken cancellationToken) { }

	internal int ReadCore(Span<byte> destination) { }

	private int ReadInternal(byte[] array, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] array, int offset, int count) { }

	internal ValueTask WriteAsyncMemory(ReadOnlyMemory<byte> source, CancellationToken cancellationToken) { }

	internal void WriteCore(ReadOnlySpan<byte> source) { }

	private void WriteInternal(byte[] array, int offset, int count) { }

}

