namespace SouthPointe.Serialization.MessagePack;

public class SerializationContext
{
	private static SerializationContext defaultContext; //Field offset: 0x0
	public readonly DateTimeOptions DateTimeOptions; //Field offset: 0x10
	public readonly EnumOptions EnumOptions; //Field offset: 0x18
	public readonly ArrayOptions ArrayOptions; //Field offset: 0x20
	public readonly MapOptions MapOptions; //Field offset: 0x28
	public readonly JsonOptions JsonOptions; //Field offset: 0x30
	public readonly TypeHandlers TypeHandlers; //Field offset: 0x38

	public static SerializationContext Default
	{
		 get { } //Length: 120
	}

	public SerializationContext() { }

	public static SerializationContext get_Default() { }

}

