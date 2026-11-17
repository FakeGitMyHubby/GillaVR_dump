namespace Liv.Lck.Core.Serialization;

[Preserve]
internal class LckJsonSerializer : T
{

	public SerializationType SerializationType
	{
		 get { } //Length: 8
	}

	[Preserve]
	public LckJsonSerializer() { }

	public T Deserialize(byte[] data) { }

	public SerializationType get_SerializationType() { }

	public byte[] Serialize(object data) { }

}

