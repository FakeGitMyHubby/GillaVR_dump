namespace PlayFab;

public interface ISerializerPlugin : T
{

	public TOut DeserializeObject(string serialized) { }

	public TOut DeserializeObject(string serialized, object serializerStrategy) { }

	public object DeserializeObject(string serialized) { }

	public string SerializeObject(object obj) { }

	public string SerializeObject(object obj, object serializerStrategy) { }

}

