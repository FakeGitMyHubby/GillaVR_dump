namespace SouthPointe.Serialization.MessagePack;

public class DynamicEnumHandler : PlayFabRequestEvent<LinkOpenIdConnectRequest>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private readonly Type type; //Field offset: 0x18
	private ITypeHandler intHandler; //Field offset: 0x20
	private ITypeHandler stringHandler; //Field offset: 0x28

	public DynamicEnumHandler(SerializationContext context, Type type) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

