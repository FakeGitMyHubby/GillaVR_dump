namespace System.Runtime.Serialization;

internal sealed class KnownTypeDataContractResolver : DataContractResolver
{
	private XmlObjectSerializerContext context; //Field offset: 0x10

	internal KnownTypeDataContractResolver(XmlObjectSerializerContext context) { }

	public override Type ResolveName(string typeName, string typeNamespace, Type declaredType, DataContractResolver knownTypeResolver) { }

	public override bool TryResolveType(Type type, Type declaredType, DataContractResolver knownTypeResolver, out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace) { }

}

