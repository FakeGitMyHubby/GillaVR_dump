namespace SouthPointe.Serialization.MessagePack;

public class Vector3Handler : IEquatable<T>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler floatHandler; //Field offset: 0x18

	public Vector3Handler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

