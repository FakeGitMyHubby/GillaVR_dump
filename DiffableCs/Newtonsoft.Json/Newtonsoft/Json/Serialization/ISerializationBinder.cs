namespace Newtonsoft.Json.Serialization;

public interface ISerializationBinder
{

	public void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	public Type BindToType(string assemblyName, string typeName) { }

}

