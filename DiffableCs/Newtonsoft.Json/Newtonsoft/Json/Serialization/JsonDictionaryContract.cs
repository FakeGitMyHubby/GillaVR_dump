namespace Newtonsoft.Json.Serialization;

public class JsonDictionaryContract : JsonContainerContract
{
	private Func<string, string> <DictionaryKeyResolver>k__BackingField; //Field offset: 0xC0
	private readonly Type <DictionaryKeyType>k__BackingField; //Field offset: 0xC8
	private readonly Type <DictionaryValueType>k__BackingField; //Field offset: 0xD0
	private JsonContract <KeyContract>k__BackingField; //Field offset: 0xD8
	private readonly Type _genericCollectionDefinitionType; //Field offset: 0xE0
	private Type _genericWrapperType; //Field offset: 0xE8
	private ObjectConstructor<object> _genericWrapperCreator; //Field offset: 0xF0
	private Func<object> _genericTemporaryDictionaryCreator; //Field offset: 0xF8
	private readonly bool <ShouldCreateWrapper>k__BackingField; //Field offset: 0x100
	private readonly ConstructorInfo _parameterizedConstructor; //Field offset: 0x108
	private ObjectConstructor<object> _overrideCreator; //Field offset: 0x110
	private ObjectConstructor<object> _parameterizedCreator; //Field offset: 0x118
	private bool <HasParameterizedCreator>k__BackingField; //Field offset: 0x120

	public Func<string, string> DictionaryKeyResolver
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type DictionaryKeyType
	{
		 get { } //Length: 8
	}

	public Type DictionaryValueType
	{
		 get { } //Length: 8
	}

	public bool HasParameterizedCreator
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool HasParameterizedCreatorInternal
	{
		 get { } //Length: 128
	}

	internal JsonContract KeyContract
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ObjectConstructor<object> OverrideCreator
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	internal ObjectConstructor<object> ParameterizedCreator
	{
		 get { } //Length: 200
	}

	internal bool ShouldCreateWrapper
	{
		 get { } //Length: 8
	}

	public JsonDictionaryContract(Type underlyingType) { }

	internal IDictionary CreateTemporaryDictionary() { }

	internal IWrappedDictionary CreateWrapper(object dictionary) { }

	public Func<string, string> get_DictionaryKeyResolver() { }

	public Type get_DictionaryKeyType() { }

	public Type get_DictionaryValueType() { }

	public bool get_HasParameterizedCreator() { }

	internal bool get_HasParameterizedCreatorInternal() { }

	internal JsonContract get_KeyContract() { }

	public ObjectConstructor<object> get_OverrideCreator() { }

	internal ObjectConstructor<object> get_ParameterizedCreator() { }

	internal bool get_ShouldCreateWrapper() { }

	public void set_DictionaryKeyResolver(Func<string, string> value) { }

	public void set_HasParameterizedCreator(bool value) { }

	internal void set_KeyContract(JsonContract value) { }

	public void set_OverrideCreator(ObjectConstructor<object> value) { }

}

