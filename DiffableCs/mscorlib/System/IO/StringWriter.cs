namespace System.IO;

[ComVisible(True)]
public class StringWriter : TextWriter
{
	private static UnicodeEncoding m_encoding; //Field offset: 0x0
	private StringBuilder _sb; //Field offset: 0x30
	private bool _isOpen; //Field offset: 0x38

	public override Encoding Encoding
	{
		 get { } //Length: 180
	}

	public StringWriter() { }

	public StringWriter(IFormatProvider formatProvider) { }

	public StringWriter(StringBuilder sb) { }

	public StringWriter(StringBuilder sb, IFormatProvider formatProvider) { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	[ComVisible(False)]
	public override Task FlushAsync() { }

	public override Encoding get_Encoding() { }

	public override string ToString() { }

	public override void Write(char value) { }

	public override void Write(char[] buffer, int index, int count) { }

	public override void Write(string value) { }

	[ComVisible(False)]
	public override Task WriteAsync(char value) { }

	[ComVisible(False)]
	public override Task WriteAsync(string value) { }

	[ComVisible(False)]
	public override Task WriteAsync(char[] buffer, int index, int count) { }

}

