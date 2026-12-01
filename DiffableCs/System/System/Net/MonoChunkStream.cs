namespace System.Net;

internal class MonoChunkStream : WebReadStream
{
	private struct <ProcessReadAsync>d__7 : IEquatable<T>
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

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class Chunk
	{
		public byte[] Bytes; //Field offset: 0x10
		public int Offset; //Field offset: 0x18

		public Chunk(byte[] chunk) { }

		public int Read(byte[] buffer, int offset, int size) { }

	}

	private readonly WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x40
	private readonly MonoChunkParser <Decoder>k__BackingField; //Field offset: 0x48

	protected MonoChunkParser Decoder
	{
		 get { } //Length: 8
	}

	protected WebHeaderCollection Headers
	{
		 get { } //Length: 8
	}

	public MonoChunkStream(WebOperation operation, Stream innerStream, WebHeaderCollection headers) { }

	private Task <>n__0(CancellationToken cancellationToken) { }

	internal override Task FinishReading(CancellationToken cancellationToken) { }

	protected MonoChunkParser get_Decoder() { }

	protected WebHeaderCollection get_Headers() { }

	protected override Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	private static void ThrowExpectingChunkTrailer() { }

}

