namespace SouthPointe.Serialization.MessagePack;

public class TimeSpanHandler : PlayFabRequestEvent<ListAssetSummariesRequest>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler longHandler; //Field offset: 0x18

	public TimeSpanHandler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

