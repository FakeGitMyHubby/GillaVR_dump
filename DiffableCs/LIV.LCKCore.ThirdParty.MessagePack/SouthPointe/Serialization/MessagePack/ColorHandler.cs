namespace SouthPointe.Serialization.MessagePack;

public class ColorHandler : IEquatable<T>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler floatHandler; //Field offset: 0x18
	private ITypeHandler stringHandler; //Field offset: 0x20
	private ITypeHandler mapHandler; //Field offset: 0x28

	public ColorHandler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

