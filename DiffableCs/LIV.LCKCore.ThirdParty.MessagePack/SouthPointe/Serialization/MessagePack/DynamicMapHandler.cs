namespace SouthPointe.Serialization.MessagePack;

public class DynamicMapHandler : PlayFabRequestEvent<LinkPSNAccountRequest>
{
	private static readonly object[] callbackParameters; //Field offset: 0x0
	private readonly SerializationContext context; //Field offset: 0x10
	private readonly Lazy<MapDefinition> lazyDefinition; //Field offset: 0x18
	private readonly ITypeHandler nameHandler; //Field offset: 0x20
	private readonly IMapNamingStrategy nameConverter; //Field offset: 0x28

	private static DynamicMapHandler() { }

	public DynamicMapHandler(SerializationContext context, Lazy<MapDefinition> lazyDefinition) { }

	private int DetermineSize(object obj, MapDefinition definition) { }

	private void InvokeCallback(object obj, MapDefinition definition) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

