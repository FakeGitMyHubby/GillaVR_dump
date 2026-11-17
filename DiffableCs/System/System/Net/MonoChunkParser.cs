namespace System.Net;

internal class MonoChunkParser
{
	[CompilerGenerated]
	private struct <<GetRewriteHandler>b__271_0>d : T4
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<BufferOffsetSize> <>t__builder; //Field offset: 0x8
		public HttpWebRequest <>4__this; //Field offset: 0x20
		private MemoryStream <ms>5__2; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum State : int
	{
		None = null,
		PartialSize = null,
		Body = null,
		BodyFinished = null,
		Trailer = null,
	}

	private WebHeaderCollection headers; //Field offset: 0x10
	private int chunkSize; //Field offset: 0x18
	private int chunkRead; //Field offset: 0x1C
	private int totalWritten; //Field offset: 0x20
	private State state; //Field offset: 0x24
	private StringBuilder saved; //Field offset: 0x28
	private bool sawCR; //Field offset: 0x30
	private bool gotit; //Field offset: 0x31
	private int trailerState; //Field offset: 0x34
	private ArrayList chunks; //Field offset: 0x38

	public int ChunkLeft
	{
		 get { } //Length: 12
	}

	public bool DataAvailable
	{
		 get { } //Length: 256
	}

	public int TotalDataSize
	{
		 get { } //Length: 8
	}

	public bool WantMore
	{
		 get { } //Length: 36
	}

	public MonoChunkParser(WebHeaderCollection headers) { }

	public int get_ChunkLeft() { }

	public bool get_DataAvailable() { }

	public int get_TotalDataSize() { }

	public bool get_WantMore() { }

	private State GetChunkSize(byte[] buffer, ref int offset, int size) { }

	private void InternalWrite(byte[] buffer, ref int offset, int size) { }

	public int Read(byte[] buffer, int offset, int size) { }

	private State ReadBody(byte[] buffer, ref int offset, int size) { }

	private State ReadCRLF(byte[] buffer, ref int offset, int size) { }

	private int ReadFromChunks(byte[] buffer, int offset, int size) { }

	private State ReadTrailer(byte[] buffer, ref int offset, int size) { }

	private static string RemoveChunkExtension(string input) { }

	private static void ThrowProtocolViolation(string message) { }

	public void Write(byte[] buffer, int offset, int size) { }

	public void WriteAndReadBack(byte[] buffer, int offset, int size, ref int read) { }

}

