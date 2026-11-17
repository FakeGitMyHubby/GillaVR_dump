namespace System.Xml;

internal class XmlRegisteredNonCachedStream : Stream
{
	protected Stream stream; //Field offset: 0x28
	private XmlDownloadManager downloadManager; //Field offset: 0x30
	private string host; //Field offset: 0x38

	public override bool CanRead
	{
		 get { } //Length: 28
	}

	public override bool CanSeek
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

	public override long Position
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	internal XmlRegisteredNonCachedStream(Stream stream, XmlDownloadManager downloadManager, string host) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	protected override void Finalize() { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void WriteByte(byte value) { }

}

