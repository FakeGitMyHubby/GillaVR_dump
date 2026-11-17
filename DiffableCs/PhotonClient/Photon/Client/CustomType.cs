namespace Photon.Client;

internal class CustomType
{
	public readonly byte Code; //Field offset: 0x10
	public readonly Type Type; //Field offset: 0x18
	public readonly SerializeStreamMethod SerializeStreamFunction; //Field offset: 0x20
	public readonly DeserializeStreamMethod DeserializeStreamFunction; //Field offset: 0x28

	public CustomType(Type type, byte code, SerializeStreamMethod serializeFunction, DeserializeStreamMethod deserializeFunction) { }

}

