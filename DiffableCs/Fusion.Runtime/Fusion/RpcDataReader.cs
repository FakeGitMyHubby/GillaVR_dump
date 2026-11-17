namespace Fusion;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct RpcDataReader
{
	private readonly ReadOnlySpan<byte> _data; //Field offset: 0x0
	private int _offset; //Field offset: 0x10

	public RpcDataReader(ReadOnlySpan<byte> data) { }

	private static int AlignOffset(int offset) { }

	private ReadOnlySpan<byte> GetAndAdvanceData(int bytes) { }

	public void Read(out T value, int size) { }

	public void Read(out T[] value, int elementSize) { }

	public void Read(out ReadOnlySpan<T> value, int elementSize) { }

	public void Read(out string value) { }

	public void Read(out string[] value) { }

	public void Read(out bool value) { }

	public void Read(out bool[] value) { }

	public void ReadCount(out T[] array) { }

}

