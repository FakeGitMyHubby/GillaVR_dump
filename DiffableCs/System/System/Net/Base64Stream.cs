namespace System.Net;

internal sealed class Base64Stream : DelegatedStream, IEquatable<T>
{
	public class Keywords
	{
		public const EventKeywords Default = null; //Field offset: 0x0
		public const EventKeywords Debug = null; //Field offset: 0x0
		public const EventKeywords EnterExit = null; //Field offset: 0x0

		public Keywords() { }

	}

	private sealed class ReadAsyncResult : LazyAsyncResult
	{
		private static readonly AsyncCallback s_onRead; //Field offset: 0x0
		private readonly Base64Stream _parent; //Field offset: 0x48
		private readonly byte[] _buffer; //Field offset: 0x50
		private readonly int _offset; //Field offset: 0x58
		private readonly int _count; //Field offset: 0x5C
		private int _read; //Field offset: 0x60

		private static ReadAsyncResult() { }

		internal ReadAsyncResult(Base64Stream parent, byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		private bool CompleteRead(IAsyncResult result) { }

		internal static int End(IAsyncResult result) { }

		private static void OnRead(IAsyncResult result) { }

		internal void Read() { }

	}

	private sealed class WriteAsyncResult : LazyAsyncResult
	{
		private static readonly AsyncCallback s_onWrite; //Field offset: 0x0
		private readonly Base64Stream _parent; //Field offset: 0x48
		private readonly byte[] _buffer; //Field offset: 0x50
		private readonly int _offset; //Field offset: 0x58
		private readonly int _count; //Field offset: 0x5C
		private int _written; //Field offset: 0x60

		private static WriteAsyncResult() { }

		internal WriteAsyncResult(Base64Stream parent, byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		private void CompleteWrite(IAsyncResult result) { }

		internal static void End(IAsyncResult result) { }

		private static void OnWrite(IAsyncResult result) { }

		internal void Write() { }

	}

	private static readonly byte[] s_base64DecodeMap; //Field offset: 0x0
	private const int SizeOfBase64EncodedChar = null; //Field offset: 0x0
	private const byte InvalidBase64Value = null; //Field offset: 0x0
	private static readonly byte[] s_base64EncodeMap; //Field offset: 0x8
	private readonly int _lineLength; //Field offset: 0x38
	private readonly Base64WriteStateInfo _writeState; //Field offset: 0x40
	private ReadStateInfo _readState; //Field offset: 0x48

	private ReadStateInfo ReadState
	{
		 get { } //Length: 112
	}

	internal Base64WriteStateInfo WriteState
	{
		 get { } //Length: 8
	}

	private static Base64Stream() { }

	internal Base64Stream(Stream stream, Base64WriteStateInfo writeStateInfo) { }

	internal Base64Stream(Base64WriteStateInfo writeStateInfo) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override void Close() { }

	public int DecodeBytes(byte[] buffer, int offset, int count) { }

	internal int EncodeBytes(byte[] buffer, int offset, int count, bool dontDeferFinalBytes, bool shouldAppendSpaceToCRLF) { }

	public int EncodeBytes(byte[] buffer, int offset, int count) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	private void FlushInternal() { }

	private ReadStateInfo get_ReadState() { }

	internal Base64WriteStateInfo get_WriteState() { }

	public string GetEncodedString() { }

	public Stream GetStream() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}

