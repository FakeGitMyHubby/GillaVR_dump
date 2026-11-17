namespace System.Xml;

internal abstract class XmlStreamNodeWriter : XmlNodeWriter
{
	private static UTF8Encoding UTF8Encoding; //Field offset: 0x0
	private Stream stream; //Field offset: 0x10
	private byte[] buffer; //Field offset: 0x18
	private int offset; //Field offset: 0x20
	private bool ownsStream; //Field offset: 0x24
	private Encoding encoding; //Field offset: 0x28

	public int BufferOffset
	{
		 get { } //Length: 8
	}

	public int Position
	{
		 get { } //Length: 48
	}

	public byte[] StreamBuffer
	{
		 get { } //Length: 8
	}

	private static XmlStreamNodeWriter() { }

	protected XmlStreamNodeWriter() { }

	protected void Advance(int count) { }

	public override void Close() { }

	private void EnsureByte() { }

	public override void Flush() { }

	protected virtual void FlushBuffer() { }

	public int get_BufferOffset() { }

	public int get_Position() { }

	public byte[] get_StreamBuffer() { }

	protected byte[] GetBuffer(int count, out int offset) { }

	protected void SetOutput(Stream stream, bool ownsStream, Encoding encoding) { }

	protected int UnsafeGetUnicodeChars(char* chars, int charCount, byte[] buffer, int offset) { }

	protected int UnsafeGetUTF8Chars(char* chars, int charCount, byte[] buffer, int offset) { }

	protected int UnsafeGetUTF8Length(char* chars, int charCount) { }

	protected void UnsafeWriteBytes(byte* bytes, int byteCount) { }

	protected void UnsafeWriteUnicodeChars(char* chars, int charCount) { }

	protected void UnsafeWriteUTF8Chars(char* chars, int charCount) { }

	protected void WriteByte(char ch) { }

	protected void WriteByte(byte b) { }

	protected void WriteBytes(char ch1, char ch2) { }

	protected void WriteBytes(byte b1, byte b2) { }

	public void WriteBytes(byte[] byteBuffer, int byteOffset, int byteCount) { }

	protected void WriteUTF8Char(int ch) { }

	protected void WriteUTF8Chars(string value) { }

	protected void WriteUTF8Chars(byte[] chars, int charOffset, int charCount) { }

}

