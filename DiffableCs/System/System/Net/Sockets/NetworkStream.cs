namespace System.Net.Sockets;

public class NetworkStream : Stream
{
	private readonly Socket _streamSocket; //Field offset: 0x28
	private readonly bool _ownsSocket; //Field offset: 0x30
	private bool _readable; //Field offset: 0x31
	private bool _writeable; //Field offset: 0x32
	private int _closeTimeout; //Field offset: 0x34
	private bool _cleanedUp; //Field offset: 0x38
	private int _currentReadTimeout; //Field offset: 0x3C
	private int _currentWriteTimeout; //Field offset: 0x40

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
		 get { } //Length: 8
	}

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	internal Socket InternalSocket
	{
		 get { } //Length: 144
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

	public override int ReadTimeout
	{
		 get { } //Length: 88
		 set { } //Length: 132
	}

	public override int WriteTimeout
	{
		 get { } //Length: 88
		 set { } //Length: 132
	}

	public NetworkStream(Socket socket) { }

	public NetworkStream(Socket socket, bool ownsSocket) { }

	public NetworkStream(Socket socket, FileAccess access, bool ownsSocket) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	public void Close(int timeout) { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	protected override void Finalize() { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	internal Socket get_InternalSocket() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	public override int get_WriteTimeout() { }

	public override int Read(byte[] buffer, int offset, int size) { }

	public override int Read(Span<byte> destination) { }

	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	public override void SetLength(long value) { }

	internal void SetSocketTimeoutOption(SocketShutdown mode, int timeout, bool silent) { }

	public override void Write(ReadOnlySpan<byte> source) { }

	public override void Write(byte[] buffer, int offset, int size) { }

	public override Task WriteAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) { }

	public override void WriteByte(byte value) { }

}

