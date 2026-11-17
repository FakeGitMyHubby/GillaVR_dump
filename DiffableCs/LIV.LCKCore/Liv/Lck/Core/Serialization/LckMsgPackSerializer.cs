namespace Liv.Lck.Core.Serialization;

[Preserve]
internal class LckMsgPackSerializer : IEquatable<BatchMeshID>
{
	private readonly MessagePackFormatter _formatter; //Field offset: 0x10

	public SerializationType SerializationType
	{
		 get { } //Length: 8
	}

	[Preserve]
	public LckMsgPackSerializer() { }

	public T Deserialize(byte[] data) { }

	public SerializationType get_SerializationType() { }

	public byte[] Serialize(object data) { }

}

