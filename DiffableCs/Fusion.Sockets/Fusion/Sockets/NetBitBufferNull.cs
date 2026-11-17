namespace Fusion.Sockets;

public struct NetBitBufferNull : IEnumerable<SimpleTuple<Face, Face>>
{
	private int _offsetBits; //Field offset: 0x0

	public int OffsetBits
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[IsReadOnly]
	public int get_OffsetBits() { }

	public void PadToByteBoundary() { }

	public void set_OffsetBits(int value) { }

	public bool WriteBoolean(bool b) { }

	public void WriteByte(byte value, int bits = null) { }

	public void WriteBytesAligned(void* buffer, int length) { }

	public void WriteBytesAligned(Span<byte> buffer) { }

	public void WriteInt32(int value, int bits = null) { }

	public void WriteInt32VarLength(int value) { }

	public void WriteInt32VarLength(int value, int blockSize) { }

	public void WriteUInt32VarLength(uint value, int blockSize) { }

	public void WriteUInt32VarLength(uint value) { }

	public void WriteUInt64VarLength(ulong value, int blockSize) { }

}

