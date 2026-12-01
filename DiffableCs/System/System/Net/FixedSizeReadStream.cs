namespace System.Net;

internal class FixedSizeReadStream : WebReadStream
{
	private delegate GetHostAddressesCallback
	{

		public GetHostAddressesCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public virtual IPAddress[] EndInvoke(IAsyncResult result) { }

		public virtual IPAddress[] Invoke(string hostName) { }

	}

	private readonly long <ContentLength>k__BackingField; //Field offset: 0x40
	private long position; //Field offset: 0x48

	public long ContentLength
	{
		 get { } //Length: 8
	}

	public FixedSizeReadStream(WebOperation operation, Stream innerStream, long contentLength) { }

	public long get_ContentLength() { }

	protected override Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

}

