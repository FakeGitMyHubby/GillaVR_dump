namespace SouthPointe.Serialization.MessagePack;

public class DynamicArrayHandler : PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private readonly Type elementType; //Field offset: 0x18
	private readonly ITypeHandler elementTypeHandler; //Field offset: 0x20

	public DynamicArrayHandler(SerializationContext context, Type type) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

