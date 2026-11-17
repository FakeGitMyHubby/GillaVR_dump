namespace SouthPointe.Serialization.MessagePack;

public class ObjectHandler : IEquatable<T>
{
	private readonly SerializationContext context; //Field offset: 0x10

	public ObjectHandler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	private object ReadArray(Format format, FormatReader reader) { }

	private object ReadExt(Format format, FormatReader reader) { }

	private object ReadMap(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

