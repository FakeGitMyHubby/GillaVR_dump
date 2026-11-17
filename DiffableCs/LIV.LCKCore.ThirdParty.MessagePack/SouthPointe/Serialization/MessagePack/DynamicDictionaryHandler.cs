namespace SouthPointe.Serialization.MessagePack;

public class DynamicDictionaryHandler : IEquatable<T>
{
	private readonly Type type; //Field offset: 0x10
	private readonly ITypeHandler keyHandler; //Field offset: 0x18
	private readonly ITypeHandler valueHandler; //Field offset: 0x20

	public DynamicDictionaryHandler(SerializationContext context, Type type) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

