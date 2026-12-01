namespace SouthPointe.Serialization.MessagePack;

public class MessagePackFormatter
{
	private SerializationContext <Context>k__BackingField; //Field offset: 0x10

	public SerializationContext Context
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MessagePackFormatter(SerializationContext context = null) { }

	public string AsJson(byte[] data) { }

	public string AsJson(Stream stream) { }

	public TValue Deserialize(byte[] bytes) { }

	public TScope Deserialize(Stream stream) { }

	public object Deserialize(Type type, byte[] bytes) { }

	public object Deserialize(Type type, Stream stream) { }

	public SerializationContext get_Context() { }

	public byte[] Serialize(T obj) { }

	public byte[] Serialize(Type type, object obj) { }

	public void Serialize(Stream stream, T obj) { }

	public void Serialize(Stream stream, Type type, object obj) { }

	public void set_Context(SerializationContext value) { }

}

