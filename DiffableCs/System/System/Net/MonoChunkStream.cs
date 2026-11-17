namespace System.Net;

internal class MonoChunkStream : WebReadStream
{
	[CompilerGenerated]
	private struct <ProcessReadAsync>d__7 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public MonoChunkStream <>4__this; //Field offset: 0x28
		public byte[] buffer; //Field offset: 0x30
		public int offset; //Field offset: 0x38
		public int size; //Field offset: 0x3C
		private byte[] <moreBytes>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class Chunk
	{
		public byte[] Bytes; //Field offset: 0x10
		public int Offset; //Field offset: 0x18

		public Chunk(byte[] chunk) { }

		public int Read(byte[] buffer, int offset, int size) { }

	}

	[CompilerGenerated]
	private readonly WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly MonoChunkParser <Decoder>k__BackingField; //Field offset: 0x48

	protected MonoChunkParser Decoder
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected WebHeaderCollection Headers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MonoChunkStream(WebOperation operation, Stream innerStream, WebHeaderCollection headers) { }

	[CompilerGenerated]
	[DebuggerHidden]
	private Task <>n__0(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<FinishReading>d__8))]
	internal override Task FinishReading(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	protected MonoChunkParser get_Decoder() { }

	[CompilerGenerated]
	protected WebHeaderCollection get_Headers() { }

	[AsyncStateMachine(typeof(<ProcessReadAsync>d__7))]
	protected override Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	private static void ThrowExpectingChunkTrailer() { }

}

