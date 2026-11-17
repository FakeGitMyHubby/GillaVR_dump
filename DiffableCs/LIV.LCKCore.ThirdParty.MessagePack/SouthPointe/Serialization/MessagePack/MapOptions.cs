namespace SouthPointe.Serialization.MessagePack;

public class MapOptions
{
	public bool RequireSerializableAttribute; //Field offset: 0x10
	public bool IgnoreAutoPropertyValues; //Field offset: 0x11
	public bool IgnoreNullOnPack; //Field offset: 0x12
	public bool IgnoreUnknownFieldOnUnpack; //Field offset: 0x13
	public bool AllowEmptyArrayOnUnpack; //Field offset: 0x14
	public IMapNamingStrategy NamingStrategy; //Field offset: 0x18
	public BindingFlags FieldFlags; //Field offset: 0x20

	public MapOptions() { }

}

