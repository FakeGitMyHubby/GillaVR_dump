namespace System.IO;

internal class ReadLinesIterator
{
	private readonly string _path; //Field offset: 0x20
	private readonly Encoding _encoding; //Field offset: 0x28
	private StreamReader _reader; //Field offset: 0x30

	private ReadLinesIterator(string path, Encoding encoding, StreamReader reader) { }

	protected override Iterator<string> Clone() { }

	internal static ReadLinesIterator CreateIterator(string path, Encoding encoding) { }

	private static ReadLinesIterator CreateIterator(string path, Encoding encoding, StreamReader reader) { }

	protected override void Dispose(bool disposing) { }

	public override bool MoveNext() { }

}

