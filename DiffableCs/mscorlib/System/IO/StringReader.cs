namespace System.IO;

[ComVisible(True)]
public class StringReader : TextReader
{
	private string _s; //Field offset: 0x18
	private int _pos; //Field offset: 0x20
	private int _length; //Field offset: 0x24

	public StringReader(string s) { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public override int Peek() { }

	public override int Read() { }

	public override int Read(out char[] buffer, int index, int count) { }

	[ComVisible(False)]
	public override Task<int> ReadAsync(char[] buffer, int index, int count) { }

	public override string ReadLine() { }

	public override string ReadToEnd() { }

}

