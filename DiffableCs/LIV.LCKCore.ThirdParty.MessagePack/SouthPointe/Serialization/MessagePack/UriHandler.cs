namespace SouthPointe.Serialization.MessagePack;

public class UriHandler : PlayFabRequestEvent<ListBuildAliasesRequest>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler stringHandler; //Field offset: 0x18

	public UriHandler(SerializationContext context) { }

	private ITypeHandler GetStringHandler() { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

