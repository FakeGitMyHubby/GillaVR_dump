namespace PlayFab.Json;

public interface IJsonSerializerStrategy
{

	public object DeserializeObject(object value, Type type) { }

	public bool TrySerializeNonPrimitiveObject(object input, out object output) { }

}

