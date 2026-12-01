namespace System.IO.Compression;

internal sealed class OutputBuffer
{
	private enum DeflaterState : int
	{
		NotStarted = null,
		SlowDownForIncompressible1 = null,
		SlowDownForIncompressible2 = null,
		StartingSmallData = null,
		CompressThenCheck = null,
		CheckingForIncompressible = null,
		HandlingSmallData = null,
	}

	private byte[] _byteBuffer; //Field offset: 0x10
	private int _pos; //Field offset: 0x18
	private uint _bitBuf; //Field offset: 0x1C
	private int _bitCount; //Field offset: 0x20

	internal int BitsInBuffer
	{
		 get { } //Length: 28
	}

	internal int BytesWritten
	{
		 get { } //Length: 8
	}

	internal int FreeBytes
	{
		 get { } //Length: 32
	}

	internal BufferState DumpState() { }

	internal void FlushBits() { }

	internal int get_BitsInBuffer() { }

	internal int get_BytesWritten() { }

	internal int get_FreeBytes() { }

	internal void RestoreState(BufferState state) { }

	internal void UpdateBuffer(byte[] output) { }

	internal void WriteBits(int n, uint bits) { }

	internal void WriteBytes(byte[] byteArray, int offset, int count) { }

	private void WriteBytesUnaligned(byte[] byteArray, int offset, int count) { }

	private void WriteByteUnaligned(byte b) { }

	internal void WriteUInt16(ushort value) { }

}

