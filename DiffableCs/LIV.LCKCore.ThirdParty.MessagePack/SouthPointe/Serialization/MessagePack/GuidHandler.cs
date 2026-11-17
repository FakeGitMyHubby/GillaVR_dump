namespace SouthPointe.Serialization.MessagePack;

public class GuidHandler : IEquatable<T>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler binaryHandler; //Field offset: 0x18
	private ITypeHandler stringHandler; //Field offset: 0x20

	public GuidHandler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

