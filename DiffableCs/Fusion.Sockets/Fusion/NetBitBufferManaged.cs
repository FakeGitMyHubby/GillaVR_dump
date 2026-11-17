namespace Fusion;

internal struct NetBitBufferManaged
{
	private const int BITCOUNT = null; //Field offset: 0x0
	private const int USEDMASK = null; //Field offset: 0x0
	private const int INDEXSHIFT = null; //Field offset: 0x0
	private const ulong MAXVALUE = null; //Field offset: 0x0
	private ulong[] _data; //Field offset: 0x0
	private int _offsetBits; //Field offset: 0x8
	private int _lengthBits; //Field offset: 0xC
	private int _lengthBytes; //Field offset: 0x10

	public ulong[] Data
	{
		[IsReadOnly]
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool DoneOrOverflow
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsOnEvenByte
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public int LengthBits
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public int LengthBytes
	{
		[IsReadOnly]
		 get { } //Length: 8
		internal set { } //Length: 104
	}

	public bool MoreToRead
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public int OffsetBits
	{
		[IsReadOnly]
		 get { } //Length: 8
		internal set { } //Length: 108
	}

	public int OffsetBytes
	{
		[IsReadOnly]
		 get { } //Length: 224
	}

	public NetBitBufferManaged(byte[] bytes) { }

	public NetBitBufferManaged(int bytes) { }

	internal int Advance(int bits, bool writing) { }

	public bool CanRead(int bits) { }

	public bool CanReadUInt32VarLength() { }

	public bool CheckBitCount(int count) { }

	public void Clear() { }

	[IsReadOnly]
	public ulong[] get_Data() { }

	[IsReadOnly]
	public bool get_DoneOrOverflow() { }

	[IsReadOnly]
	public bool get_IsOnEvenByte() { }

	[IsReadOnly]
	public int get_LengthBits() { }

	[IsReadOnly]
	public int get_LengthBytes() { }

	[IsReadOnly]
	public bool get_MoreToRead() { }

	[IsReadOnly]
	public int get_OffsetBits() { }

	[IsReadOnly]
	public int get_OffsetBytes() { }

	public void PadToByteBoundary() { }

	private ulong Peek(int bits) { }

	public bool PeekBoolean() { }

	private ulong Read(int bits) { }

	public bool ReadBoolean() { }

	public byte ReadByte(int bits = null) { }

	public int ReadInt32(int bits = null) { }

	public int ReadInt32VarLength() { }

	public int ReadInt32VarLength(int blockSize) { }

	public long ReadInt64VarLength(int blockSize) { }

	public uint ReadUInt32VarLength() { }

	public uint ReadUInt32VarLength(int blockSize) { }

	public ulong ReadUInt64(int bits = null) { }

	public ulong ReadUInt64VarLength(int blockSize) { }

	internal void set_Data(ulong[] value) { }

	internal void set_LengthBytes(int value) { }

	internal void set_OffsetBits(int value) { }

	internal Nullable<uint> TryReadUInt32VarLength(int blockSize) { }

	public void Write(ulong value, int bits) { }

	public void WriteByte(byte value, int bits = null) { }

	public void WriteInt32(int value, int bits = null) { }

	public void WriteInt32VarLength(int value, int blockSize) { }

	public void WriteInt32VarLength(int value) { }

	public void WriteInt64VarLength(long value, int blockSize) { }

	public void WriteSlow(ulong value, int bits) { }

	public void WriteUInt32(uint value, int bits = null) { }

	public void WriteUInt32VarLength(uint value) { }

	public void WriteUInt32VarLength(uint value, int blockSize) { }

	public void WriteUInt64(ulong value, int bits = null) { }

	public void WriteUInt64VarLength(ulong value, int blockSize) { }

}

