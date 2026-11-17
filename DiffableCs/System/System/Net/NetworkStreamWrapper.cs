namespace System.Net;

internal class NetworkStreamWrapper : Stream
{
	private TcpClient _client; //Field offset: 0x28
	private NetworkStream _networkStream; //Field offset: 0x30

	public override bool CanRead
	{
		 get { } //Length: 28
	}

	public override bool CanSeek
	{
		 get { } //Length: 28
	}

	public override bool CanTimeout
	{
		 get { } //Length: 28
	}

	public override bool CanWrite
	{
		 get { } //Length: 28
	}

	public override long Length
	{
		 get { } //Length: 28
	}

	internal NetworkStream NetworkStream
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override long Position
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	public override int ReadTimeout
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	internal IPAddress ServerAddress
	{
		 get { } //Length: 148
	}

	internal Socket Socket
	{
		 get { } //Length: 24
	}

	protected bool UsingSecureStream
	{
		 get { } //Length: 124
	}

	public override int WriteTimeout
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	internal NetworkStreamWrapper(TcpClient client) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	public void Close(int timeout) { }

	internal void CloseSocket() { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	internal NetworkStream get_NetworkStream() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	internal IPAddress get_ServerAddress() { }

	internal Socket get_Socket() { }

	protected bool get_UsingSecureStream() { }

	public override int get_WriteTimeout() { }

	public override int Read(byte[] buffer, int offset, int size) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	internal void set_NetworkStream(NetworkStream value) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	public override void SetLength(long value) { }

	internal void SetSocketTimeoutOption(int timeout) { }

	public override void Write(byte[] buffer, int offset, int size) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

