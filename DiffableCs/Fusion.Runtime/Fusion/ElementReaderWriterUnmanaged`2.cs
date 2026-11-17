namespace Fusion;

public struct ElementReaderWriterUnmanaged`2 : Action<ListGroupInvitationsResponse>
{
	private static IElementReaderWriter<T> Instance; //Field offset: 0x0

	public int GetElementHashCode(T element) { }

	public int GetElementWordCount() { }

	public static IElementReaderWriter<T> GetInstance() { }

	public T Read(byte* data, int index) { }

	public T Read(ReadOnlySpan<byte> data) { }

	public T ReadRef(byte* data, int index) { }

	public T ReadRef(Span<byte> data) { }

	public void Write(byte* data, int index, T element) { }

	public void Write(Span<byte> data, T element) { }

}

