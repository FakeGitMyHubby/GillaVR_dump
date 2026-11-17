namespace System.IO.Compression;

internal class DeflateStreamNative
{
	[UnmanagedFunctionPointer(2)]
	private delegate UnmanagedReadOrWrite
	{

		public UnmanagedReadOrWrite(object object, nint method) { }

		public virtual int Invoke(nint buffer, int length, nint data) { }

	}

	private delegate WriteMethod
	{

		public WriteMethod(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(byte[] array, int offset, int count, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(byte[] array, int offset, int count) { }

	}

	private UnmanagedReadOrWrite feeder; //Field offset: 0x10
	private Stream base_stream; //Field offset: 0x18
	private SafeDeflateStreamHandle z_stream; //Field offset: 0x20
	private GCHandle data; //Field offset: 0x28
	private bool disposed; //Field offset: 0x30
	private byte[] io_buffer; //Field offset: 0x38
	private Exception last_error; //Field offset: 0x40

	private DeflateStreamNative() { }

	private void CheckResult(int result, string where) { }

	private static int CloseZStream(nint stream) { }

	public static DeflateStreamNative Create(Stream compressedStream, CompressionMode mode, bool gzip) { }

	private static SafeDeflateStreamHandle CreateZStream(CompressionMode compress, bool gzip, UnmanagedReadOrWrite feeder, nint data) { }

	public void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public void Flush() { }

	private static int Flush(SafeDeflateStreamHandle stream) { }

	public int ReadZStream(nint buffer, int length) { }

	private static int ReadZStream(SafeDeflateStreamHandle stream, nint buffer, int length) { }

	private int UnmanagedRead(nint buffer, int length) { }

	[MonoPInvokeCallback(typeof(UnmanagedReadOrWrite))]
	private static int UnmanagedRead(nint buffer, int length, nint data) { }

	[MonoPInvokeCallback(typeof(UnmanagedReadOrWrite))]
	private static int UnmanagedWrite(nint buffer, int length, nint data) { }

	private int UnmanagedWrite(nint buffer, int length) { }

	public void WriteZStream(nint buffer, int length) { }

	private static int WriteZStream(SafeDeflateStreamHandle stream, nint buffer, int length) { }

}

