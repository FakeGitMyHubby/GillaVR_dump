namespace SouthPointe.Serialization.MessagePack;

public class Color32Handler : PlayFabRequestEvent<LinkKongregateAccountRequest>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler byteHandler; //Field offset: 0x18
	private ITypeHandler stringHandler; //Field offset: 0x20
	private ITypeHandler mapHandler; //Field offset: 0x28

	public Color32Handler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

