namespace Photon.Client;

public class ByteArraySlice : IEnumerable<KeyValuePair<TKey, TValue>>
{
	public byte[] Buffer; //Field offset: 0x10
	public int Offset; //Field offset: 0x18
	public int Count; //Field offset: 0x1C
	private readonly ByteArraySlicePool returnPool; //Field offset: 0x20
	private readonly int stackIndex; //Field offset: 0x28

	internal ByteArraySlice(ByteArraySlicePool returnPool, int stackIndex) { }

	public ByteArraySlice(byte[] buffer, int offset = null, int count = null) { }

	public ByteArraySlice() { }

	public void Dispose() { }

	public bool Release() { }

	public void Reset() { }

}

