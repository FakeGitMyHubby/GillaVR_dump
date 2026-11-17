namespace Fusion;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct RpcDataWriter
{
	private readonly Span<byte> _data; //Field offset: 0x0
	private int _offset; //Field offset: 0x10

	public RpcDataWriter(Span<byte> data) { }

	private static int AlignOffset(int offset) { }

	private Span<byte> GetAndAdvanceData(int bytes) { }

	public static int GetBytePayloadSize(int count, int elementSize) { }

	public static int GetBytePayloadSize(int size) { }

	public static int GetPayloadSize(string[] strings) { }

	public static int GetPayloadSize(string str) { }

	public static int GetPayloadSize(bool value) { }

	public static int GetPayloadSize(bool[] value) { }

	public void Write(bool[] value) { }

	public void Write(string[] value) { }

	public void Write(ReadOnlySpan<T> value, int elementSize) { }

	public void Write(T[] value, int elementSize) { }

	public void Write(T value, int size) { }

	public void Write(string value) { }

	public void Write(bool value) { }

	public void WriteCount(T[] array) { }

}

