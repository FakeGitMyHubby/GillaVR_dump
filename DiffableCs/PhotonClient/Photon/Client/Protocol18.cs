namespace Photon.Client;

public class Protocol18 : Protocol
{
	public enum GpType : byte
	{
		Unknown = null,
		Array = null,
		Boolean = null,
		Byte = null,
		ByteArray = null,
		ObjectArray = null,
		Short = null,
		Float = null,
		Dictionary = null,
		Double = null,
		Hashtable = null,
		Integer = null,
		IntegerArray = null,
		Long = null,
		String = null,
		StringArray = null,
		Custom = null,
		Null = null,
		EventData = null,
		OperationRequest = null,
		OperationResponse = null,
	}

	private static readonly byte[] boolMasks; //Field offset: 0x0
	private readonly byte[] versionBytes; //Field offset: 0x18
	private readonly double[] memDoubleBlock; //Field offset: 0x20
	private readonly float[] memFloatBlock; //Field offset: 0x28
	private readonly byte[] memCustomTypeBodyLengthSerialized; //Field offset: 0x30
	private readonly byte[] memCompressedUInt32; //Field offset: 0x38
	private byte[] memCompressedUInt64; //Field offset: 0x40

	public override string ProtocolType
	{
		 get { } //Length: 64
	}

	public override byte[] VersionBytes
	{
		 get { } //Length: 8
	}

	private static Protocol18() { }

	public Protocol18() { }

	private int DecodeZigZag32(uint value) { }

	private long DecodeZigZag64(ulong value) { }

	public override object Deserialize(StreamBuffer din, byte type, DeserializationFlags flags = null) { }

	public override byte DeserializeByte(StreamBuffer din) { }

	public override DisconnectMessage DeserializeDisconnectMessage(StreamBuffer stream) { }

	public override EventData DeserializeEventData(StreamBuffer din, EventData target = null, DeserializationFlags flags = null) { }

	public override OperationRequest DeserializeOperationRequest(StreamBuffer din, DeserializationFlags flags = null) { }

	public override OperationResponse DeserializeOperationResponse(StreamBuffer stream, DeserializationFlags flags = null) { }

	public override short DeserializeShort(StreamBuffer din) { }

	private uint EncodeZigZag32(int value) { }

	private ulong EncodeZigZag64(long value) { }

	public override string get_ProtocolType() { }

	public override byte[] get_VersionBytes() { }

	private static Type GetAllowedDictionaryKeyTypes(GpType gpType) { }

	private static Type GetClrArrayType(GpType gpType) { }

	private GpType GetCodeOfType(Type type) { }

	private GpType GetCodeOfTypeCode(TypeCode type) { }

	private Type GetDictArrayType(StreamBuffer stream) { }

	private object Read(StreamBuffer stream, byte gpType, DeserializationFlags flags = null, ParameterDictionary parameters = null) { }

	private object Read(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	private Array ReadArrayInArray(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	internal bool ReadBoolean(StreamBuffer stream) { }

	private bool[] ReadBooleanArray(StreamBuffer stream) { }

	internal byte ReadByte(StreamBuffer stream) { }

	internal byte[] ReadByteArray(StreamBuffer stream) { }

	internal int ReadCompressedInt32(StreamBuffer stream) { }

	internal int[] ReadCompressedInt32Array(StreamBuffer stream) { }

	internal long ReadCompressedInt64(StreamBuffer stream) { }

	internal long[] ReadCompressedInt64Array(StreamBuffer stream) { }

	private uint ReadCompressedUInt32(StreamBuffer stream) { }

	private ulong ReadCompressedUInt64(StreamBuffer stream) { }

	public object ReadCustomType(StreamBuffer stream, byte gpType = null) { }

	private object ReadCustomTypeArray(StreamBuffer stream) { }

	private IDictionary ReadDictionary(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	private IDictionary[] ReadDictionaryArray(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	private bool ReadDictionaryElements(StreamBuffer stream, GpType keyReadType, GpType valueReadType, IDictionary dictionary, DeserializationFlags flags, ParameterDictionary parameters) { }

	private Type ReadDictionaryType(StreamBuffer stream, out GpType keyReadType, out GpType valueReadType) { }

	private Type ReadDictionaryType(StreamBuffer stream) { }

	internal double ReadDouble(StreamBuffer stream) { }

	private double[] ReadDoubleArray(StreamBuffer stream) { }

	public PhotonHashtable ReadHashtable(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	private PhotonHashtable[] ReadHashtableArray(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	internal int ReadInt1(StreamBuffer stream, bool signNegative) { }

	internal short ReadInt16(StreamBuffer stream) { }

	internal short[] ReadInt16Array(StreamBuffer stream) { }

	internal int ReadInt2(StreamBuffer stream, bool signNegative) { }

	internal int ReadInt32(StreamBuffer stream) { }

	internal long ReadInt64(StreamBuffer stream) { }

	public int[] ReadIntArray(StreamBuffer stream) { }

	internal ByteArraySlice ReadNonAllocByteArray(StreamBuffer stream) { }

	private object[] ReadObjectArray(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	private ParameterDictionary ReadParameterDictionary(StreamBuffer stream, ParameterDictionary target = null, DeserializationFlags flags = null) { }

	internal float ReadSingle(StreamBuffer stream) { }

	private float[] ReadSingleArray(StreamBuffer stream) { }

	internal string ReadString(StreamBuffer stream) { }

	internal string[] ReadStringArray(StreamBuffer stream) { }

	internal ushort ReadUShort(StreamBuffer stream) { }

	private StructWrapper[] ReadWrapperArray(StreamBuffer stream, DeserializationFlags flags, ParameterDictionary parameters) { }

	public override void Serialize(StreamBuffer dout, object serObject, bool setType) { }

	public override void SerializeEventData(StreamBuffer stream, EventData serObject, bool setType) { }

	private void SerializeOperationRequest(StreamBuffer stream, OperationRequest operation, bool setType) { }

	public override void SerializeOperationRequest(StreamBuffer stream, byte operationCode, ParameterDictionary parameters, bool setType) { }

	public override void SerializeOperationResponse(StreamBuffer stream, OperationResponse serObject, bool setType) { }

	public override void SerializeShort(StreamBuffer dout, short serObject, bool setType) { }

	public override void SerializeString(StreamBuffer dout, string serObject, bool setType) { }

	internal void Write(StreamBuffer stream, object value, bool writeType) { }

	private void Write(StreamBuffer stream, object value, GpType gpType, bool writeType) { }

	private bool WriteArrayHeader(StreamBuffer stream, Type type) { }

	private void WriteArrayInArray(StreamBuffer stream, object value, bool writeType) { }

	private void WriteArraySegmentByte(StreamBuffer stream, ArraySegment<byte> seg, bool writeType) { }

	private bool WriteArrayType(StreamBuffer stream, Type type, out GpType writeType) { }

	internal void WriteBoolArray(StreamBuffer stream, bool[] value, bool writeType) { }

	internal void WriteBoolean(StreamBuffer stream, bool value, bool writeType) { }

	internal void WriteByte(StreamBuffer stream, byte value, bool writeType) { }

	internal void WriteByteArray(StreamBuffer stream, byte[] value, bool writeType) { }

	private void WriteByteArraySlice(StreamBuffer stream, ByteArraySlice buffer, bool writeType) { }

	private void WriteCompressedInt32(StreamBuffer stream, int value, bool writeType) { }

	private void WriteCompressedInt64(StreamBuffer stream, long value, bool writeType) { }

	private void WriteCompressedUInt32(StreamBuffer stream, uint value) { }

	private int WriteCompressedUInt32(byte[] buffer, uint value) { }

	private void WriteCompressedUInt64(StreamBuffer stream, ulong value) { }

	private void WriteCustomType(StreamBuffer stream, object value, bool writeType) { }

	private void WriteCustomTypeArray(StreamBuffer stream, object value, bool writeType) { }

	private void WriteCustomTypeBody(CustomType customType, StreamBuffer stream, object value) { }

	private void WriteDictionary(StreamBuffer stream, object dict, bool setType) { }

	private void WriteDictionaryArray(StreamBuffer stream, IDictionary[] dictArray, bool writeType) { }

	private void WriteDictionaryElements(StreamBuffer stream, IDictionary dictionary, GpType keyWriteType, GpType valueWriteType) { }

	private void WriteDictionaryHeader(StreamBuffer stream, Type type, out GpType keyWriteType, out GpType valueWriteType) { }

	internal void WriteDouble(StreamBuffer stream, double value, bool writeType) { }

	internal void WriteDoubleArray(StreamBuffer stream, double[] values, bool setType) { }

	private void WriteHashtable(StreamBuffer stream, object value, bool writeType) { }

	private void WriteHashtableArray(StreamBuffer stream, object value, bool writeType) { }

	internal void WriteInt16(StreamBuffer stream, short value, bool writeType) { }

	internal void WriteInt16Array(StreamBuffer stream, short[] value, bool writeType) { }

	internal void WriteInt32ArrayCompressed(StreamBuffer stream, int[] value, bool writeType) { }

	private void WriteInt64ArrayCompressed(StreamBuffer stream, long[] values, bool setType) { }

	private void WriteIntLength(StreamBuffer stream, int value) { }

	private void WriteObjectArray(StreamBuffer stream, object array, bool writeType) { }

	private void WriteObjectArray(StreamBuffer stream, IList array, bool writeType) { }

	private void WriteParameterTable(StreamBuffer stream, ParameterDictionary parameters) { }

	private void WriteParameterTable(StreamBuffer stream, Dictionary<byte, object> parameters) { }

	internal void WriteSingle(StreamBuffer stream, float value, bool writeType) { }

	internal void WriteSingleArray(StreamBuffer stream, float[] values, bool setType) { }

	internal void WriteString(StreamBuffer stream, string value, bool writeType) { }

	internal void WriteStringArray(StreamBuffer stream, object value0, bool writeType) { }

	internal void WriteUShort(StreamBuffer stream, ushort value) { }

	private void WriteVarInt32(StreamBuffer stream, int value, bool writeType) { }

}

