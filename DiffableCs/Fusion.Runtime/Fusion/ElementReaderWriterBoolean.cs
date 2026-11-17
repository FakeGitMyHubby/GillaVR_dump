namespace Fusion;

public struct ElementReaderWriterBoolean : Action<ListGroupBlocksResponse>
{
	private static IElementReaderWriter<bool> Instance; //Field offset: 0x0

	public int GetElementHashCode(bool val) { }

	public int GetElementWordCount() { }

	public static IElementReaderWriter<bool> GetInstance() { }

	public bool Read(byte* data, int index) { }

	public bool Read(ReadOnlySpan<byte> data) { }

	public bool ReadRef(byte* data, int index) { }

	public bool ReadRef(Span<byte> data) { }

	public void Write(byte* data, int index, bool val) { }

	public void Write(Span<byte> data, bool val) { }

}

