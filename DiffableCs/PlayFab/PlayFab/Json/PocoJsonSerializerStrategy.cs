namespace PlayFab.Json;

[GeneratedCode("simple-json", "1.0.0")]
public class PocoJsonSerializerStrategy : Action<GetLanguageListResponse>
{
	internal static readonly Type[] EmptyTypes; //Field offset: 0x0
	internal static readonly Type[] ArrayConstructorParameterTypes; //Field offset: 0x8
	private static readonly string[] Iso8601Format; //Field offset: 0x10
	internal IDictionary<Type, ConstructorDelegate> ConstructorCache; //Field offset: 0x10
	internal IDictionary<Type, IDictionary<MemberInfo, GetDelegate>> GetCache; //Field offset: 0x18
	internal IDictionary<Type, IDictionary<string, KeyValuePair<Type, SetDelegate>>> SetCache; //Field offset: 0x20

	private static PocoJsonSerializerStrategy() { }

	public PocoJsonSerializerStrategy() { }

	internal virtual ConstructorDelegate ContructorDelegateFactory(Type key) { }

	public virtual object DeserializeObject(object value, Type type) { }

	internal virtual IDictionary<MemberInfo, GetDelegate> GetterValueFactory(Type type) { }

	protected virtual string MapClrMemberNameToJsonFieldName(MemberInfo memberInfo) { }

	protected virtual void MapClrMemberNameToJsonFieldName(MemberInfo memberInfo, out string jsonName, out JsonProperty jsonProp) { }

	protected virtual object SerializeEnum(Enum p) { }

	internal virtual IDictionary<string, KeyValuePair<Type, SetDelegate>> SetterValueFactory(Type type) { }

	protected virtual bool TrySerializeKnownTypes(object input, out object output) { }

	public virtual bool TrySerializeNonPrimitiveObject(object input, out object output) { }

	protected virtual bool TrySerializeUnknownTypes(object input, out object output) { }

}

