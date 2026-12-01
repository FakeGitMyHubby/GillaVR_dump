namespace SouthPointe.Serialization.MessagePack;

public class DecimalHandler : PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler intArrayHandler; //Field offset: 0x18

	public DecimalHandler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

