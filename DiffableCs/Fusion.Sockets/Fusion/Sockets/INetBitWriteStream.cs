namespace Fusion.Sockets;

public interface INetBitWriteStream
{

	public int OffsetBits
	{
		 get { } //Length: 0
	}

	public int get_OffsetBits() { }

	public void PadToByteBoundary() { }

	public bool WriteBoolean(bool b) { }

	public void WriteBytesAligned(void* buffer, int length) { }

	public void WriteBytesAligned(Span<byte> buffer) { }

	public void WriteInt32(int value, int bits = null) { }

	public void WriteInt32VarLength(int value) { }

	public void WriteInt32VarLength(int value, int blockSize) { }

	public void WriteUInt64VarLength(ulong value, int blockSize) { }

}

