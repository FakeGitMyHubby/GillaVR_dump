namespace SouthPointe.Serialization.MessagePack;

public class FormatReader
{
	private readonly Stream stream; //Field offset: 0x10
	private byte[] buffer; //Field offset: 0x18

	internal long Position
	{
		 get { } //Length: 28
	}

	public FormatReader(Stream stream) { }

	private void FastForward(long offset) { }

	internal long get_Position() { }

	public int ReadArrayLength(Format format) { }

	public byte[] ReadBin16() { }

	public byte[] ReadBin32() { }

	public byte[] ReadBin8() { }

	internal byte[] ReadBytesOfLength(int length) { }

	public uint ReadExtLength(Format format) { }

	public sbyte ReadExtType(Format format) { }

	public string ReadFixStr(Format format) { }

	public float ReadFloat32() { }

	public double ReadFloat64() { }

	public Format ReadFormat() { }

	public short ReadInt16() { }

	public int ReadInt32() { }

	public long ReadInt64() { }

	public sbyte ReadInt8() { }

	public int ReadMapLength(Format format) { }

	public sbyte ReadNegativeFixInt(Format format) { }

	public byte ReadPositiveFixInt(Format format) { }

	public string ReadStr16() { }

	public string ReadStr32() { }

	public string ReadStr8() { }

	private string ReadStringOfLength(int length) { }

	public ushort ReadUInt16() { }

	public uint ReadUInt32() { }

	public ulong ReadUInt64() { }

	public byte ReadUInt8() { }

	public void Skip() { }

}

