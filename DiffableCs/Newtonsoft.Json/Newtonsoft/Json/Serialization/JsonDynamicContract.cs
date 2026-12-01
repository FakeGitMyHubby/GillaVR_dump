namespace Newtonsoft.Json.Serialization;

public class JsonDynamicContract : JsonContainerContract
{
	private readonly JsonPropertyCollection <Properties>k__BackingField; //Field offset: 0xC0
	private Func<string, string> <PropertyNameResolver>k__BackingField; //Field offset: 0xC8
	private readonly ThreadSafeStore<string, CallSite<Func<CallSite, object, object>>> _callSiteGetters; //Field offset: 0xD0
	private readonly ThreadSafeStore<string, CallSite<Func<CallSite, object, object, object>>> _callSiteSetters; //Field offset: 0xD8

	public JsonPropertyCollection Properties
	{
		 get { } //Length: 8
	}

	public Func<string, string> PropertyNameResolver
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonDynamicContract(Type underlyingType) { }

	private static CallSite<Func<CallSite, object, object>> CreateCallSiteGetter(string name) { }

	private static CallSite<Func<CallSite, object, object, object>> CreateCallSiteSetter(string name) { }

	public JsonPropertyCollection get_Properties() { }

	public Func<string, string> get_PropertyNameResolver() { }

	public void set_PropertyNameResolver(Func<string, string> value) { }

	internal bool TryGetMember(IDynamicMetaObjectProvider dynamicProvider, string name, out object value) { }

	internal bool TrySetMember(IDynamicMetaObjectProvider dynamicProvider, string name, object value) { }

}

