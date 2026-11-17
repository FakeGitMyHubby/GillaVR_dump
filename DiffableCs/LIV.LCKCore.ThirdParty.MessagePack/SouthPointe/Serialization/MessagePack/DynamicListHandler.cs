namespace SouthPointe.Serialization.MessagePack;

public class DynamicListHandler : IEquatable<T>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private readonly Type innerType; //Field offset: 0x18
	private readonly ITypeHandler innerTypeHandler; //Field offset: 0x20

	public DynamicListHandler(SerializationContext context, Type type) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

