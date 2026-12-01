namespace Fusion;

public struct ElementReaderWriterString`1 : IProperty<Vector2>
{
	private static IElementReaderWriter<string> Instance; //Field offset: 0x0

	public int GetElementHashCode(string element) { }

	public int GetElementWordCount() { }

	public static IElementReaderWriter<string> GetInstance() { }

	public string Read(byte* data, int index) { }

	public string Read(ReadOnlySpan<byte> data) { }

	public string ReadRef(byte* data, int index) { }

	public string ReadRef(Span<byte> data) { }

	public void Write(byte* data, int index, string element) { }

	public void Write(Span<byte> data, string element) { }

}

