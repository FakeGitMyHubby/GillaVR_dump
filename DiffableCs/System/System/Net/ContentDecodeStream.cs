namespace System.Net;

internal class ContentDecodeStream : WebReadStream
{
	private class ReadBufferState
	{
		public byte[] Buffer; //Field offset: 0x10
		public int Offset; //Field offset: 0x18
		public int Count; //Field offset: 0x1C
		public int InitialCount; //Field offset: 0x20
		public HttpStreamAsyncResult Ares; //Field offset: 0x28

		public ReadBufferState(byte[] buffer, int offset, int count, HttpStreamAsyncResult ares) { }

	}

	[CompilerGenerated]
	private readonly Stream <OriginalInnerStream>k__BackingField; //Field offset: 0x40

	private Stream OriginalInnerStream
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private ContentDecodeStream(WebOperation operation, Stream decodeStream, Stream originalInnerStream) { }

	public static ContentDecodeStream Create(WebOperation operation, Stream innerStream, Mode mode) { }

	internal override Task FinishReading(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	private Stream get_OriginalInnerStream() { }

	protected override Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

}

