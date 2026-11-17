namespace System.Net.Sockets;

internal sealed class SocketAsyncResult : IOAsyncResult
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass355_0
	{
		public Socket <>4__this; //Field offset: 0x10
		public IOSelectorJob job; //Field offset: 0x18
		public nint handle; //Field offset: 0x20

		public <>c__DisplayClass355_0() { }

		internal void <QueueIOSelectorJob>b__0(Task t) { }

	}

	public Socket socket; //Field offset: 0x30
	public SocketOperation operation; //Field offset: 0x38
	private Exception DelayedException; //Field offset: 0x40
	public EndPoint EndPoint; //Field offset: 0x48
	public Memory<byte> Buffer; //Field offset: 0x50
	public int Offset; //Field offset: 0x60
	public int Size; //Field offset: 0x64
	public SocketFlags SockFlags; //Field offset: 0x68
	public Socket AcceptSocket; //Field offset: 0x70
	public IPAddress[] Addresses; //Field offset: 0x78
	public int Port; //Field offset: 0x80
	public IList<ArraySegment<byte>> Buffers; //Field offset: 0x88
	public bool ReuseSocket; //Field offset: 0x90
	public int CurrentAddress; //Field offset: 0x94
	public Socket AcceptedSocket; //Field offset: 0x98
	public int Total; //Field offset: 0xA0
	internal int error; //Field offset: 0xA4
	public int EndCalled; //Field offset: 0xA8

	public SocketError ErrorCode
	{
		 get { } //Length: 132
	}

	public nint Handle
	{
		 get { } //Length: 20
	}

	public SocketAsyncResult() { }

	public SocketAsyncResult(Socket socket, AsyncCallback callback, object state, SocketOperation operation) { }

	public void CheckIfThrowDelayedException() { }

	public void Complete() { }

	public void Complete(bool synch) { }

	public void Complete(int total) { }

	public void Complete(Exception e, bool synch) { }

	public void Complete(Exception e) { }

	public void Complete(Socket s) { }

	public void Complete(Socket s, int total) { }

	internal override void CompleteDisposed() { }

	public SocketError get_ErrorCode() { }

	public nint get_Handle() { }

	public void Init(Socket socket, AsyncCallback callback, object state, SocketOperation operation) { }

}

