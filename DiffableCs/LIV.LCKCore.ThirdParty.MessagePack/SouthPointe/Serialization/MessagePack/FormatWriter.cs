namespace SouthPointe.Serialization.MessagePack;

public class FormatWriter
{
	private readonly Stream stream; //Field offset: 0x10
	private byte[] buffer; //Field offset: 0x18

	public FormatWriter(Stream stream) { }

	public void Write(string value) { }

	public void Write(double value) { }

	public void Write(float value) { }

	public void Write(long value) { }

	public void Write(int value) { }

	public void Write(short value) { }

	public void Write(sbyte value) { }

	public void Write(byte[] bytes) { }

	public void Write(uint value) { }

	public void Write(ushort value) { }

	public void Write(byte value) { }

	public void Write(bool value) { }

	public void Write(ulong value) { }

	public void WriteArrayHeader(int length) { }

	public void WriteBinHeader(int length) { }

	public void WriteExtHeader(uint length, sbyte extType) { }

	public void WriteFormat(byte formatValue) { }

	public void WriteInt16(short value) { }

	public void WriteInt32(int value) { }

	public void WriteInt64(long value) { }

	public void WriteInt8(sbyte value) { }

	public void WriteMapHeader(int length) { }

	public void WriteNegativeFixInt(sbyte value) { }

	public void WriteNil() { }

	public void WritePositiveFixInt(byte value) { }

	public void WriteRawByte(byte value) { }

	public void WriteUInt16(ushort value) { }

	public void WriteUInt32(uint value) { }

	public void WriteUInt64(ulong value) { }

	public void WriteUInt8(byte value) { }

}

