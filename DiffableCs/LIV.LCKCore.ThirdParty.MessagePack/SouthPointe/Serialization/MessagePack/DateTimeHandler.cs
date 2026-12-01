namespace SouthPointe.Serialization.MessagePack;

public class DateTimeHandler : PlayFabRequestEvent<LinkNintendoServiceAccountRequest>, T
{
	private static readonly DateTime epoch; //Field offset: 0x0
	private readonly SerializationContext context; //Field offset: 0x10
	private ITypeHandler stringHandler; //Field offset: 0x18
	private ITypeHandler doubleHandler; //Field offset: 0x20

	public sbyte ExtType
	{
		 get { } //Length: 8
	}

	private static DateTimeHandler() { }

	public DateTimeHandler(SerializationContext context) { }

	public sbyte get_ExtType() { }

	public object Read(Format format, FormatReader reader) { }

	public object ReadExt(uint length, FormatReader reader) { }

	public void Write(object obj, FormatWriter writer) { }

}

