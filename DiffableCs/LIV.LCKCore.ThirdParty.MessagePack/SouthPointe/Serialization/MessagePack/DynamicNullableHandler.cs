namespace SouthPointe.Serialization.MessagePack;

public class DynamicNullableHandler : IEquatable<T>
{
	private readonly ITypeHandler underlyingTypeHandler; //Field offset: 0x10

	public DynamicNullableHandler(SerializationContext context, Type type) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

