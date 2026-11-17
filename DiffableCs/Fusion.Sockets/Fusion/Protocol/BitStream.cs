namespace Fusion.Protocol;

public class BitStream
{
	private int _ptr; //Field offset: 0x10
	private int _size; //Field offset: 0x14
	private byte[] _data; //Field offset: 0x18
	private bool _write; //Field offset: 0x20

	public int BytesRequired
	{
		 get { } //Length: 92
	}

	public int Capacity
	{
		 get { } //Length: 24
	}

	public byte[] Data
	{
		 get { } //Length: 8
	}

	public bool Done
	{
		 get { } //Length: 16
	}

	public bool IsEvenBytes
	{
		 get { } //Length: 16
	}

	public bool Overflowing
	{
		 get { } //Length: 16
	}

	public int Position
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	public bool Reading
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public int Size
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public bool Writing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BitStream(byte[] arr) { }

	public BitStream(int size) { }

	public BitStream() { }

	public BitStream(byte[] arr, int size) { }

	public bool CanRead(int bits) { }

	public bool CanRead() { }

	public bool CanWrite() { }

	public bool CanWrite(int bits) { }

	public bool Condition(bool condition) { }

	public void CopyFromArray(byte[] array) { }

	public void Expand() { }

	public int get_BytesRequired() { }

	public int get_Capacity() { }

	public byte[] get_Data() { }

	public bool get_Done() { }

	public bool get_IsEvenBytes() { }

	public bool get_Overflowing() { }

	public int get_Position() { }

	public bool get_Reading() { }

	public int get_Size() { }

	public bool get_Writing() { }

	private byte InternalReadByte(int bits) { }

	private void InternalWriteByte(byte value, int bits) { }

	public bool ReadBool() { }

	public bool ReadBoolean() { }

	public byte ReadByte() { }

	public byte ReadByte(int bits) { }

	public void ReadByteArray(byte[] to, int offset, int count) { }

	public void ReadByteArray(byte[] to, int count) { }

	public void ReadByteArray(byte[] to) { }

	public byte[] ReadByteArray(int size) { }

	public byte[] ReadByteArrayLengthPrefixed() { }

	public char ReadChar() { }

	public double ReadDouble() { }

	public float ReadFloat() { }

	public Guid ReadGuid() { }

	public int ReadInt() { }

	public int ReadInt(int bits) { }

	public int ReadInt_Shifted(int bits, int shift) { }

	public long ReadLong() { }

	public long ReadLong(int bits) { }

	public sbyte ReadSByte() { }

	public short ReadShort(int bits) { }

	public short ReadShort() { }

	public string ReadString(Encoding encoding) { }

	public string ReadString() { }

	public uint ReadUInt() { }

	public uint ReadUInt(int bits) { }

	public ulong ReadULong(int bits) { }

	public ulong ReadULong() { }

	public ushort ReadUShort() { }

	public ushort ReadUShort(int bits) { }

	public void Reset(int byteSize) { }

	public void Reset() { }

	public void ResetFast(int byteSize) { }

	public int RoundToByte() { }

	public void Serialize(ref byte[] array, ref int length, int fixedSize) { }

	public void Serialize(ref byte[] array, ref int length) { }

	public void Serialize(ref byte[] value) { }

	public void Serialize(ref int[] value) { }

	public void Serialize(ref int value, int bits) { }

	public void Serialize(ref int value) { }

	public void Serialize(ref ulong value, int bits) { }

	public void Serialize(ref uint value, int bits) { }

	public void Serialize(ref uint value) { }

	public void Serialize(ref byte value) { }

	public void Serialize(ref ulong value) { }

	public void Serialize(ref long value) { }

	public void Serialize(ref double value) { }

	public void Serialize(ref string value) { }

	public void Serialize(ref byte[] value, int fixedSize) { }

	public void Serialize(ref bool value) { }

	public void Serialize(ref float value) { }

	public void Serialize(int* v, int bits) { }

	public void Serialize(byte* v) { }

	public void Serialize(sbyte* v) { }

	public void Serialize(short* v) { }

	public void Serialize(ushort* v) { }

	public void Serialize(int* v) { }

	public void Serialize(uint* v, int bits) { }

	public void Serialize(uint* v) { }

	public void Serialize(long* v) { }

	public void Serialize(ulong* v) { }

	public void SerializeArray(ref T[] array, ArrayElementSerializer<T> serializer) { }

	public void SerializeArrayLength(ref T[] array) { }

	public void SerializeBuffer(byte* buffer, int length) { }

	public void SerializeBuffer(sbyte* buffer, int length) { }

	public void SerializeBuffer(short* buffer, int length) { }

	public void SerializeBuffer(ushort* buffer, int length) { }

	public void SerializeBuffer(int* buffer, int length) { }

	public void SerializeBuffer(uint* buffer, int length) { }

	public void SerializeBuffer(long* buffer, int length) { }

	public void SerializeBuffer(ulong* buffer, int length) { }

	public void set_Position(int value) { }

	public void set_Reading(bool value) { }

	public void set_Size(int value) { }

	public void set_Writing(bool value) { }

	public void SetBuffer(byte[] arr) { }

	public void SetBuffer(byte[] arr, int size) { }

	public byte[] ToArray() { }

	public bool WriteBool(bool value) { }

	public bool WriteBoolean(bool value) { }

	public void WriteByte(byte value, int bits) { }

	public void WriteByte(byte value) { }

	public void WriteByteArray(byte[] from, int offset, int count) { }

	public void WriteByteArray(byte[] from, int count) { }

	public void WriteByteArray(byte[] from) { }

	public void WriteByteArrayLengthPrefixed(byte[] array, int maxLength) { }

	public void WriteByteArrayLengthPrefixed(byte[] array) { }

	public static void WriteByteAt(byte[] data, int ptr, int bits, byte value) { }

	public void WriteChar(char value) { }

	public void WriteDouble(double value) { }

	public void WriteFloat(float value) { }

	public void WriteGuid(Guid guid) { }

	public void WriteInt(int value, int bits) { }

	public void WriteInt(int value) { }

	public void WriteInt_Shifted(int value, int bits, int shift) { }

	public void WriteLong(long value) { }

	public void WriteLong(long value, int bits) { }

	public void WriteSByte(sbyte value) { }

	public void WriteShort(short value) { }

	public void WriteShort(short value, int bits) { }

	public void WriteString(string value, Encoding encoding) { }

	public void WriteString(string value) { }

	public void WriteUInt(uint value) { }

	public void WriteUInt(uint value, int bits) { }

	public void WriteULong(ulong value) { }

	public void WriteULong(ulong value, int bits) { }

	public void WriteUShort(ushort value) { }

	public void WriteUShort(ushort value, int bits) { }

}

