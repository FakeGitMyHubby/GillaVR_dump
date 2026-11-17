namespace Photon.Client;

public abstract class Protocol
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPAddress, string> <>9__61_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetIpAddresses>b__61_0(IPAddress x) { }

	}

	internal static readonly Dictionary<Type, CustomType> TypeDict; //Field offset: 0x0
	internal static readonly Dictionary<byte, CustomType> CodeDict; //Field offset: 0x8
	public readonly ByteArraySlicePool ByteArraySlicePool; //Field offset: 0x10

	public abstract string ProtocolType
	{
		 get { } //Length: 0
	}

	public abstract byte[] VersionBytes
	{
		 get { } //Length: 0
	}

	private static Protocol() { }

	protected Protocol() { }

	public object Deserialize(byte[] serializedData) { }

	public object Deserialize(StreamBuffer stream) { }

	public abstract object Deserialize(StreamBuffer din, byte type, DeserializationFlags flags = null) { }

	public abstract byte DeserializeByte(StreamBuffer din) { }

	public abstract DisconnectMessage DeserializeDisconnectMessage(StreamBuffer stream) { }

	public abstract EventData DeserializeEventData(StreamBuffer din, EventData target = null, DeserializationFlags flags = null) { }

	public object DeserializeMessage(StreamBuffer stream) { }

	public abstract OperationRequest DeserializeOperationRequest(StreamBuffer din, DeserializationFlags flags = null) { }

	public abstract OperationResponse DeserializeOperationResponse(StreamBuffer stream, DeserializationFlags flags = null) { }

	public abstract short DeserializeShort(StreamBuffer din) { }

	public abstract string get_ProtocolType() { }

	public abstract byte[] get_VersionBytes() { }

	public byte[] Serialize(object obj) { }

	public abstract void Serialize(StreamBuffer dout, object serObject, bool setType) { }

	public abstract void SerializeEventData(StreamBuffer stream, EventData serObject, bool setType) { }

	internal void SerializeMessage(StreamBuffer ms, object msg) { }

	public abstract void SerializeOperationRequest(StreamBuffer stream, byte operationCode, ParameterDictionary parameters, bool setType) { }

	public abstract void SerializeOperationResponse(StreamBuffer stream, OperationResponse serObject, bool setType) { }

	public abstract void SerializeShort(StreamBuffer dout, short serObject, bool setType) { }

	public abstract void SerializeString(StreamBuffer dout, string serObject, bool setType) { }

	public static bool TryRegisterType(Type type, byte typeCode, SerializeStreamMethod serializeFunction, DeserializeStreamMethod deserializeFunction) { }

}

