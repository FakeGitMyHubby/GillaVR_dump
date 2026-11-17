namespace Photon.Client;

public class Protocol16 : Protocol
{
	public enum DeserializationFlags : int
	{
		None = null,
		AllowPooledByteArray = null,
		WrapIncomingStructs = null,
	}

	private static readonly float[] memFloatBlock; //Field offset: 0x0
	private static readonly byte[] memFloatBlockBytes; //Field offset: 0x8
	private readonly byte[] versionBytes; //Field offset: 0x18
	private readonly byte[] memShort; //Field offset: 0x20
	private readonly long[] memLongBlock; //Field offset: 0x28
	private readonly byte[] memLongBlockBytes; //Field offset: 0x30
	private readonly double[] memDoubleBlock; //Field offset: 0x38
	private readonly byte[] memDoubleBlockBytes; //Field offset: 0x40
	private readonly byte[] memInteger; //Field offset: 0x48
	private readonly byte[] memLong; //Field offset: 0x50
	private readonly byte[] memFloat; //Field offset: 0x58
	private readonly byte[] memDouble; //Field offset: 0x60

	public override string ProtocolType
	{
		 get { } //Length: 64
	}

	public override byte[] VersionBytes
	{
		 get { } //Length: 8
	}

	private static Protocol16() { }

	public Protocol16() { }

	private Array CreateArrayByType(byte arrayType, short length) { }

	public override object Deserialize(StreamBuffer din, byte type, DeserializationFlags flags = null) { }

	private Array DeserializeArray(StreamBuffer din) { }

	private bool DeserializeBoolean(StreamBuffer din) { }

	public override byte DeserializeByte(StreamBuffer din) { }

	private byte[] DeserializeByteArray(StreamBuffer din, int size = null) { }

	private object DeserializeCustom(StreamBuffer din, byte customTypeCode, DeserializationFlags flags = null) { }

	private IDictionary DeserializeDictionary(StreamBuffer din) { }

	private bool DeserializeDictionaryArray(StreamBuffer din, short size, out Array arrayResult) { }

	private Type DeserializeDictionaryType(StreamBuffer reader, out byte keyTypeCode, out byte valTypeCode) { }

	public override DisconnectMessage DeserializeDisconnectMessage(StreamBuffer stream) { }

	private double DeserializeDouble(StreamBuffer din) { }

	public override EventData DeserializeEventData(StreamBuffer din, EventData target = null, DeserializationFlags flags = null) { }

	private float DeserializeFloat(StreamBuffer din) { }

	private PhotonHashtable DeserializeHashTable(StreamBuffer din) { }

	private int[] DeserializeIntArray(StreamBuffer din, int size = null) { }

	private int DeserializeInteger(StreamBuffer din) { }

	private long DeserializeLong(StreamBuffer din) { }

	private object[] DeserializeObjectArray(StreamBuffer din) { }

	public override OperationRequest DeserializeOperationRequest(StreamBuffer din, DeserializationFlags flags) { }

	public override OperationResponse DeserializeOperationResponse(StreamBuffer stream, DeserializationFlags flags = null) { }

	private ParameterDictionary DeserializeParameterDictionary(StreamBuffer stream, ParameterDictionary target = null, DeserializationFlags flags = null) { }

	private Dictionary<byte, object> DeserializeParameterTable(StreamBuffer stream, Dictionary<byte, object> target = null) { }

	public override short DeserializeShort(StreamBuffer din) { }

	private string DeserializeString(StreamBuffer din) { }

	private string[] DeserializeStringArray(StreamBuffer din) { }

	public override string get_ProtocolType() { }

	public override byte[] get_VersionBytes() { }

	private GpType GetCodeOfType(Type type) { }

	private Type GetTypeOfCode(byte typeCode) { }

	public override void Serialize(StreamBuffer dout, object serObject, bool setType) { }

	private void SerializeArray(StreamBuffer dout, Array serObject, bool setType) { }

	private void SerializeBoolean(StreamBuffer dout, bool serObject, bool setType) { }

	private void SerializeByte(StreamBuffer dout, byte serObject, bool setType) { }

	private void SerializeByteArray(StreamBuffer dout, byte[] serObject, bool setType) { }

	private void SerializeByteArraySegment(StreamBuffer dout, byte[] serObject, int offset, int count, bool setType) { }

	private bool SerializeCustom(StreamBuffer dout, object serObject) { }

	private void SerializeDictionary(StreamBuffer dout, IDictionary serObject, bool setType) { }

	private void SerializeDictionaryElements(StreamBuffer writer, object dict, bool setKeyType, bool setValueType) { }

	private void SerializeDictionaryHeader(StreamBuffer writer, Type dictType) { }

	private void SerializeDictionaryHeader(StreamBuffer writer, object dict, out bool setKeyType, out bool setValueType) { }

	private void SerializeDouble(StreamBuffer dout, double serObject, bool setType) { }

	public override void SerializeEventData(StreamBuffer stream, EventData serObject, bool setType) { }

	private void SerializeFloat(StreamBuffer dout, float serObject, bool setType) { }

	private void SerializeHashTable(StreamBuffer dout, PhotonHashtable serObject, bool setType) { }

	private void SerializeIntArrayOptimized(StreamBuffer inWriter, int[] serObject, bool setType) { }

	private void SerializeInteger(StreamBuffer dout, int serObject, bool setType) { }

	public void SerializeLengthAsShort(StreamBuffer dout, int serObject, string type) { }

	private void SerializeLong(StreamBuffer dout, long serObject, bool setType) { }

	private void SerializeObjectArray(StreamBuffer dout, IList objects, bool setType) { }

	public override void SerializeOperationRequest(StreamBuffer stream, byte operationCode, ParameterDictionary parameters, bool setType) { }

	public void SerializeOperationRequest(StreamBuffer stream, OperationRequest operation, bool setType) { }

	public override void SerializeOperationResponse(StreamBuffer stream, OperationResponse serObject, bool setType) { }

	private void SerializeParameterTable(StreamBuffer stream, ParameterDictionary parameters) { }

	[Obsolete("Use ParameterDictionary instead of Dictionary<byte, object>.")]
	private void SerializeParameterTable(StreamBuffer stream, Dictionary<byte, object> parameters) { }

	public override void SerializeShort(StreamBuffer dout, short serObject, bool setType) { }

	public override void SerializeString(StreamBuffer stream, string value, bool setType) { }

	private void SerializeStringArray(StreamBuffer dout, string[] serObject, bool setType) { }

}

