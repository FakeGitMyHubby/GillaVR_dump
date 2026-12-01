namespace Liv.Lck.Core.Serialization;

internal class LckMsgPackSerializer : T
{
	private readonly MessagePackFormatter _formatter; //Field offset: 0x10

	public SerializationType SerializationType
	{
		 get { } //Length: 8
	}

	public LckMsgPackSerializer() { }

	public T Deserialize(byte[] data) { }

	public SerializationType get_SerializationType() { }

	public byte[] Serialize(object data) { }

}

