namespace SouthPointe.Serialization.MessagePack;

public class Vector3IntHandler : PlayFabRequestEvent<ListBuildSummariesRequest>
{
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler intHandler; //Field offset: 0x18

	public Vector3IntHandler(SerializationContext context) { }

	public object Read(Format format, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

