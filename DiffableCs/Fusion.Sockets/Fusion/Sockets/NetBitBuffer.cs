namespace Fusion.Sockets;

public struct NetBitBuffer : IEnumerable<Record<TValue>>, T
{
	internal static class SubnetMask
	{
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private static NetAddress[] <SubnetMasks>k__BackingField; //Field offset: 0x0

		public static NetAddress[] SubnetMasks
		{
			[CompilerGenerated]
			 get { } //Length: 88
			[CompilerGenerated]
			private set { } //Length: 104
		}

		private static SubnetMask() { }

		[CompilerGenerated]
		public static NetAddress[] get_SubnetMasks() { }

		public static NetAddress GetNetworkAddress(NetAddress netAddress, NetAddress subnetMask) { }

		public static bool IsSameSubNet(NetAddress addressA, NetAddress addressB, NetAddress[] subnetMasks = null) { }

		[CompilerGenerated]
		private static void set_SubnetMasks(NetAddress[] value) { }

	}

	private const int BITCOUNT = null; //Field offset: 0x0
	private const int USEDMASK = null; //Field offset: 0x0
	private const int INDEXSHIFT = null; //Field offset: 0x0
	private const int BYTESHIFT = null; //Field offset: 0x0
	private const ulong MAXVALUE = null; //Field offset: 0x0
	public NetAddress Address; //Field offset: 0x0
	internal NetBitBuffer* Next; //Field offset: 0x18
	internal NetBitBufferBlock* _block; //Field offset: 0x20
	internal NetBitBuffer* _allocNext; //Field offset: 0x28
	private int _group; //Field offset: 0x30
	private ulong* _data; //Field offset: 0x38
	private ulong* _dataBlockOriginal; //Field offset: 0x40
	private int _offsetBits; //Field offset: 0x48
	private int _lengthBits; //Field offset: 0x4C
	private int _lengthBytes; //Field offset: 0x50

	public int BytesRemaining
	{
		[IsReadOnly]
		 get { } //Length: 104
	}

	public ulong* Data
	{
		[IsReadOnly]
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool Done
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool DoneOrOverflow
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	internal short Group
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 16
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

	public int OffsetBitsUnsafe
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int OffsetBytes
	{
		[IsReadOnly]
		 get { } //Length: 224
	}

	public bool Overflow
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	internal bool OverflowOrLessThanOneByteRemaining
	{
		[IsReadOnly]
		 get { } //Length: 20
	}

	internal NetPacketType PacketType
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 12
	}

	internal int Advance(int bits, bool writing) { }

	public static NetBitBuffer* Allocate(int group, int size) { }

	public bool CanRead(int bits) { }

	public bool CanReadUInt32VarLength() { }

	public bool CanWrite(int bits) { }

	public bool CheckBitCount(int count) { }

	public void Clear(Nullable<int> clearLength = null) { }

	public static string Dump(NetBitBuffer* buffer, int columns = null) { }

	private void Fusion.ILogDumpable.Dump(StringBuilder builder) { }

	[IsReadOnly]
	public int get_BytesRemaining() { }

	[IsReadOnly]
	public ulong* get_Data() { }

	[IsReadOnly]
	public bool get_Done() { }

	[IsReadOnly]
	public bool get_DoneOrOverflow() { }

	[IsReadOnly]
	internal short get_Group() { }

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
	public int get_OffsetBitsUnsafe() { }

	[IsReadOnly]
	public int get_OffsetBytes() { }

	[IsReadOnly]
	public bool get_Overflow() { }

	[IsReadOnly]
	internal bool get_OverflowOrLessThanOneByteRemaining() { }

	[IsReadOnly]
	internal NetPacketType get_PacketType() { }

	internal Span<byte> GetData(NetBitBufferRange range) { }

	public byte* GetDataPointer() { }

	public static Offset GetOffset(NetBitBuffer* buffer) { }

	public void PadToByteBoundary() { }

	public byte* PadToByteBoundaryAndGetPtr() { }

	private ulong Peek(int bits) { }

	public bool PeekBoolean() { }

	internal static Span<byte> Raw(NetBitBuffer* buffer) { }

	private ulong Read(int bits) { }

	public bool ReadBoolean() { }

	public byte ReadByte(int bits = null) { }

	public void ReadBytesAligned(void* buffer, int length) { }

	public void ReadBytesAligned(Span<byte> buffer) { }

	public void ReadBytesAligned(byte[] buffer, int length) { }

	public double ReadDouble() { }

	public short ReadInt16(int bits = null) { }

	public int ReadInt32(int bits = null) { }

	public int ReadInt32VarLength() { }

	public int ReadInt32VarLength(int blockSize) { }

	public long ReadInt64(int bits = null) { }

	public long ReadInt64VarLength(int blockSize) { }

	public float ReadSingle() { }

	public string ReadString() { }

	public string ReadString(Encoding encoding) { }

	public ushort ReadUInt16(int bits = null) { }

	public uint ReadUInt32(int bits = null) { }

	public uint ReadUInt32VarLength(int blockSize) { }

	public uint ReadUInt32VarLength() { }

	public ulong ReadUInt64(int bits = null) { }

	public ulong ReadUInt64VarLength(int blockSize) { }

	public static void Release(NetBitBuffer* buffer) { }

	public static void ReleaseRef(ref NetBitBuffer* buffer) { }

	public void ReplaceDataFromBlockWithTemp(int tempSize) { }

	public void SeekToByteBoundary() { }

	internal void set_Data(ulong* value) { }

	internal void set_Group(short value) { }

	internal void set_LengthBytes(int value) { }

	internal void set_OffsetBits(int value) { }

	public void set_OffsetBitsUnsafe(int value) { }

	internal void set_PacketType(NetPacketType value) { }

	public void SetBufferLengthBytes(ulong* buffer, int lenghtInBytes) { }

	internal bool TryGetRangeByteAligned(int byteCount, out NetBitBufferRange range) { }

	public bool TryReadBoolean(out bool result) { }

	public bool TryReadInt32VarLength(out int result) { }

	public bool TryReadInt32VarLength(int blockSize, out int result) { }

	public Nullable<bool> TryReadInt32VarLengthBoolPrefixed(out int result) { }

	public bool TryReadUInt32(out uint result) { }

	public Nullable<bool> TryReadUInt32BoolPrefixed(out uint result) { }

	public bool TryReadUInt32VarLength(int blockSize, out uint result) { }

	public bool TryReadUInt32VarLength(out uint result) { }

	internal Nullable<uint> TryReadUInt32VarLength(int blockSize) { }

	public Nullable<bool> TryReadUInt32VarLengthBoolPrefixed(out uint result) { }

	public bool TryReadUInt64VarLength(int blockSize, out ulong result) { }

	public Nullable<bool> TryReadUInt64VarLengthBoolPrefixed(int blockSize, out ulong result) { }

	public void Write(ulong value, int bits) { }

	public bool WriteBoolean(bool value) { }

	public void WriteByte(byte value, int bits = null) { }

	public void WriteBytesAligned(Span<byte> buffer) { }

	public void WriteBytesAligned(void* buffer, int length) { }

	public void WriteBytesAligned(byte[] buffer, int length) { }

	public void WriteDouble(double value) { }

	public void WriteInt16(short value, int bits = null) { }

	public void WriteInt32(int value, int bits = null) { }

	public void WriteInt32AtOffset(int value, int offset, int bits) { }

	public void WriteInt32VarLength(int value, int blockSize) { }

	public void WriteInt32VarLength(int value) { }

	public void WriteInt64(long value, int bits = null) { }

	public void WriteInt64VarLength(long value, int blockSize) { }

	public void WriteSingle(float value) { }

	public void WriteSlow(ulong value, int bits) { }

	public void WriteString(string value) { }

	public void WriteString(string value, Encoding encoding) { }

	public void WriteUInt16(ushort value, int bits = null) { }

	public void WriteUInt32(uint value, int bits = null) { }

	public void WriteUInt32VarLength(uint value, int blockSize) { }

	public void WriteUInt32VarLength(uint value) { }

	public void WriteUInt64(ulong value, int bits = null) { }

	public void WriteUInt64AtOffset(ulong value, int offset, int bits) { }

	public void WriteUInt64VarLength(ulong value, int blockSize) { }

}

