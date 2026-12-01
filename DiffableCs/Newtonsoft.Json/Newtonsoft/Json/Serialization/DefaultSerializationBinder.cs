namespace Newtonsoft.Json.Serialization;

public class DefaultSerializationBinder : SerializationBinder, T
{
	internal static readonly DefaultSerializationBinder Instance; //Field offset: 0x0
	private readonly ThreadSafeStore<StructMultiKey<string, string>, Type> _typeCache; //Field offset: 0x10

	private static DefaultSerializationBinder() { }

	public DefaultSerializationBinder() { }

	public override void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	public override Type BindToType(string assemblyName, string typeName) { }

	private Type GetGenericTypeFromTypeName(string typeName, Assembly assembly) { }

	private Type GetTypeByName(StructMultiKey<string, string> typeNameKey) { }

	private Type GetTypeFromTypeNameKey(StructMultiKey<string, string> typeNameKey) { }

}

