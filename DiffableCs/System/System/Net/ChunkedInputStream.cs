namespace System.Net;

internal class ChunkedInputStream : RequestStream
{
	[CompilerGenerated]
	private struct <ProcessReadAsync>d__2 : T4
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public BufferedReadStream <>4__this; //Field offset: 0x28
		public int size; //Field offset: 0x30
		public byte[] buffer; //Field offset: 0x38
		public int offset; //Field offset: 0x40
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private bool disposed; //Field offset: 0x50
	private MonoChunkParser decoder; //Field offset: 0x58
	private HttpListenerContext context; //Field offset: 0x60
	private bool no_more_data; //Field offset: 0x68

	public MonoChunkParser Decoder
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ChunkedInputStream(HttpListenerContext context, Stream stream, byte[] buffer, int offset, int length) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state) { }

	public override void Close() { }

	public override int EndRead(IAsyncResult ares) { }

	public MonoChunkParser get_Decoder() { }

	private void OnRead(IAsyncResult base_ares) { }

	public override int Read(out byte[] buffer, int offset, int count) { }

	public void set_Decoder(MonoChunkParser value) { }

}

