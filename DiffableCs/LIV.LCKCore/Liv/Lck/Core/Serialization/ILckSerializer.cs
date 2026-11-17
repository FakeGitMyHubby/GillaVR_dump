namespace Liv.Lck.Core.Serialization;

public interface ILckSerializer
{

	public SerializationType SerializationType
	{
		 get { } //Length: 0
	}

	public T Deserialize(byte[] data) { }

	public SerializationType get_SerializationType() { }

	public byte[] Serialize(object data) { }

}

