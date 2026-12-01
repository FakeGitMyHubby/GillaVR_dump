namespace Newtonsoft.Json.Serialization;

public class JsonObjectContract : JsonContainerContract
{
	private MemberSerialization <MemberSerialization>k__BackingField; //Field offset: 0xBC
	private Nullable<MissingMemberHandling> <MissingMemberHandling>k__BackingField; //Field offset: 0xC0
	private Nullable<Required> <ItemRequired>k__BackingField; //Field offset: 0xC8
	private Nullable<NullValueHandling> <ItemNullValueHandling>k__BackingField; //Field offset: 0xD0
	private readonly JsonPropertyCollection <Properties>k__BackingField; //Field offset: 0xD8
	private ExtensionDataSetter <ExtensionDataSetter>k__BackingField; //Field offset: 0xE0
	private ExtensionDataGetter <ExtensionDataGetter>k__BackingField; //Field offset: 0xE8
	private Func<string, string> <ExtensionDataNameResolver>k__BackingField; //Field offset: 0xF0
	internal bool ExtensionDataIsJToken; //Field offset: 0xF8
	private Nullable<bool> _hasRequiredOrDefaultValueProperties; //Field offset: 0xF9
	private ObjectConstructor<object> _overrideCreator; //Field offset: 0x100
	private ObjectConstructor<object> _parameterizedCreator; //Field offset: 0x108
	private JsonPropertyCollection _creatorParameters; //Field offset: 0x110
	private Type _extensionDataValueType; //Field offset: 0x118

	public JsonPropertyCollection CreatorParameters
	{
		 get { } //Length: 116
	}

	public ExtensionDataGetter ExtensionDataGetter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Func<string, string> ExtensionDataNameResolver
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ExtensionDataSetter ExtensionDataSetter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type ExtensionDataValueType
	{
		 get { } //Length: 8
		 set { } //Length: 204
	}

	internal bool HasRequiredOrDefaultValueProperties
	{
		 get { } //Length: 1008
	}

	public Nullable<NullValueHandling> ItemNullValueHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<Required> ItemRequired
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MemberSerialization MemberSerialization
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<MissingMemberHandling> MissingMemberHandling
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
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public JsonPropertyCollection Properties
	{
		 get { } //Length: 8
	}

	public JsonObjectContract(Type underlyingType) { }

	public JsonPropertyCollection get_CreatorParameters() { }

	public ExtensionDataGetter get_ExtensionDataGetter() { }

	public Func<string, string> get_ExtensionDataNameResolver() { }

	public ExtensionDataSetter get_ExtensionDataSetter() { }

	public Type get_ExtensionDataValueType() { }

	internal bool get_HasRequiredOrDefaultValueProperties() { }

	public Nullable<NullValueHandling> get_ItemNullValueHandling() { }

	public Nullable<Required> get_ItemRequired() { }

	public MemberSerialization get_MemberSerialization() { }

	public Nullable<MissingMemberHandling> get_MissingMemberHandling() { }

	public ObjectConstructor<object> get_OverrideCreator() { }

	internal ObjectConstructor<object> get_ParameterizedCreator() { }

	public JsonPropertyCollection get_Properties() { }

	internal object GetUninitializedObject() { }

	public void set_ExtensionDataGetter(ExtensionDataGetter value) { }

	public void set_ExtensionDataNameResolver(Func<string, string> value) { }

	public void set_ExtensionDataSetter(ExtensionDataSetter value) { }

	public void set_ExtensionDataValueType(Type value) { }

	public void set_ItemNullValueHandling(Nullable<NullValueHandling> value) { }

	public void set_ItemRequired(Nullable<Required> value) { }

	public void set_MemberSerialization(MemberSerialization value) { }

	public void set_MissingMemberHandling(Nullable<MissingMemberHandling> value) { }

	public void set_OverrideCreator(ObjectConstructor<object> value) { }

	internal void set_ParameterizedCreator(ObjectConstructor<object> value) { }

}

