namespace SouthPointe.Serialization.MessagePack;

public class MessagePackFormatter
{
	[CompilerGenerated]
	private SerializationContext <Context>k__BackingField; //Field offset: 0x10

	public SerializationContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MessagePackFormatter(SerializationContext context = null) { }

	public string AsJson(byte[] data) { }

	public string AsJson(Stream stream) { }

	public T Deserialize(byte[] bytes) { }

	public T Deserialize(Stream stream) { }

	public object Deserialize(Type type, byte[] bytes) { }

	public object Deserialize(Type type, Stream stream) { }

	[CompilerGenerated]
	public SerializationContext get_Context() { }

	public byte[] Serialize(T obj) { }

	public byte[] Serialize(Type type, object obj) { }

	public void Serialize(Stream stream, T obj) { }

	public void Serialize(Stream stream, Type type, object obj) { }

	[CompilerGenerated]
	public void set_Context(SerializationContext value) { }

}

