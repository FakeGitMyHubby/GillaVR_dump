namespace Liv.Lck.Core.Serialization;

internal class LckJsonSerializer : PlayFabRequestEvent<PublishDraftItemRequest>
{

	public SerializationType SerializationType
	{
		 get { } //Length: 8
	}

	public LckJsonSerializer() { }

	public T Deserialize(byte[] data) { }

	public SerializationType get_SerializationType() { }

	public byte[] Serialize(object data) { }

}

