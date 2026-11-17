namespace System.Diagnostics;

internal class AsyncStreamReader
{
	private Stream stream; //Field offset: 0x10
	private Encoding encoding; //Field offset: 0x18
	private Decoder decoder; //Field offset: 0x20
	private byte[] byteBuffer; //Field offset: 0x28
	private char[] charBuffer; //Field offset: 0x30
	private bool cancelOperation; //Field offset: 0x38
	private ManualResetEvent eofEvent; //Field offset: 0x40
	private object syncObject; //Field offset: 0x48
	private IAsyncResult asyncReadResult; //Field offset: 0x50

	internal void CancelOperation() { }

	public virtual void Close() { }

	protected virtual void Dispose(bool disposing) { }

}

