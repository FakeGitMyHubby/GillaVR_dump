namespace Newtonsoft.Json.Serialization;

public class CamelCasePropertyNamesContractResolver : DefaultContractResolver
{
	private static readonly object TypeContractCacheLock; //Field offset: 0x0
	private static readonly DefaultJsonNameTable NameTable; //Field offset: 0x8
	private static Dictionary<StructMultiKey<Type, Type>, JsonContract> _contractCache; //Field offset: 0x10

	private static CamelCasePropertyNamesContractResolver() { }

	public CamelCasePropertyNamesContractResolver() { }

	internal override DefaultJsonNameTable GetNameTable() { }

	public override JsonContract ResolveContract(Type type) { }

}

