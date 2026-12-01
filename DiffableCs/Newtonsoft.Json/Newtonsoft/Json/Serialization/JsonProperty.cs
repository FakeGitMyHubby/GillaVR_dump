namespace Newtonsoft.Json.Serialization;

public class JsonProperty
{
	internal Nullable<Required> _required; //Field offset: 0x10
	internal bool _hasExplicitDefaultValue; //Field offset: 0x18
	private object _defaultValue; //Field offset: 0x20
	private bool _hasGeneratedDefaultValue; //Field offset: 0x28
	private string _propertyName; //Field offset: 0x30
	internal bool _skipPropertyNameEscape; //Field offset: 0x38
	private Type _propertyType; //Field offset: 0x40
	private JsonContract <PropertyContract>k__BackingField; //Field offset: 0x48
	private Type <DeclaringType>k__BackingField; //Field offset: 0x50
	private Nullable<int> <Order>k__BackingField; //Field offset: 0x58
	private string <UnderlyingName>k__BackingField; //Field offset: 0x60
	private IValueProvider <ValueProvider>k__BackingField; //Field offset: 0x68
	private IAttributeProvider <AttributeProvider>k__BackingField; //Field offset: 0x70
	private JsonConverter <Converter>k__BackingField; //Field offset: 0x78
	private bool <Ignored>k__BackingField; //Field offset: 0x80
	private bool <Readable>k__BackingField; //Field offset: 0x81
	private bool <Writable>k__BackingField; //Field offset: 0x82
	private bool <HasMemberAttribute>k__BackingField; //Field offset: 0x83
	private Nullable<bool> <IsReference>k__BackingField; //Field offset: 0x84
	private Nullable<NullValueHandling> <NullValueHandling>k__BackingField; //Field offset: 0x88
	private Nullable<DefaultValueHandling> <DefaultValueHandling>k__BackingField; //Field offset: 0x90
	private Nullable<ReferenceLoopHandling> <ReferenceLoopHandling>k__BackingField; //Field offset: 0x98
	private Nullable<ObjectCreationHandling> <ObjectCreationHandling>k__BackingField; //Field offset: 0xA0
	private Nullable<TypeNameHandling> <TypeNameHandling>k__BackingField; //Field offset: 0xA8
	private Predicate<object> <ShouldSerialize>k__BackingField; //Field offset: 0xB0
	private Predicate<object> <ShouldDeserialize>k__BackingField; //Field offset: 0xB8
	private Predicate<object> <GetIsSpecified>k__BackingField; //Field offset: 0xC0
	private Action<object, object> <SetIsSpecified>k__BackingField; //Field offset: 0xC8
	private JsonConverter <ItemConverter>k__BackingField; //Field offset: 0xD0
	private Nullable<bool> <ItemIsReference>k__BackingField; //Field offset: 0xD8
	private Nullable<TypeNameHandling> <ItemTypeNameHandling>k__BackingField; //Field offset: 0xDC
	private Nullable<ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField; //Field offset: 0xE4

	public IAttributeProvider AttributeProvider
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonConverter Converter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type DeclaringType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object DefaultValue
	{
		 get { } //Length: 24
		 set { } //Length: 16
	}

	public Nullable<DefaultValueHandling> DefaultValueHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Predicate<object> GetIsSpecified
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool HasMemberAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Ignored
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> IsReference
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsRequiredSpecified
	{
		 get { } //Length: 60
	}

	public JsonConverter ItemConverter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> ItemIsReference
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<TypeNameHandling> ItemTypeNameHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonConverter MemberConverter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<NullValueHandling> NullValueHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<ObjectCreationHandling> ObjectCreationHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<int> Order
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal JsonContract PropertyContract
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string PropertyName
	{
		 get { } //Length: 8
		 set { } //Length: 152
	}

	public Type PropertyType
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public bool Readable
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<ReferenceLoopHandling> ReferenceLoopHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Required Required
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public Action<object, object> SetIsSpecified
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Predicate<object> ShouldDeserialize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Predicate<object> ShouldSerialize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<TypeNameHandling> TypeNameHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string UnderlyingName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IValueProvider ValueProvider
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Writable
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonProperty() { }

	public IAttributeProvider get_AttributeProvider() { }

	public JsonConverter get_Converter() { }

	public Type get_DeclaringType() { }

	public object get_DefaultValue() { }

	public Nullable<DefaultValueHandling> get_DefaultValueHandling() { }

	public Predicate<object> get_GetIsSpecified() { }

	public bool get_HasMemberAttribute() { }

	public bool get_Ignored() { }

	public Nullable<bool> get_IsReference() { }

	public bool get_IsRequiredSpecified() { }

	public JsonConverter get_ItemConverter() { }

	public Nullable<bool> get_ItemIsReference() { }

	public Nullable<ReferenceLoopHandling> get_ItemReferenceLoopHandling() { }

	public Nullable<TypeNameHandling> get_ItemTypeNameHandling() { }

	public JsonConverter get_MemberConverter() { }

	public Nullable<NullValueHandling> get_NullValueHandling() { }

	public Nullable<ObjectCreationHandling> get_ObjectCreationHandling() { }

	public Nullable<int> get_Order() { }

	internal JsonContract get_PropertyContract() { }

	public string get_PropertyName() { }

	public Type get_PropertyType() { }

	public bool get_Readable() { }

	public Nullable<ReferenceLoopHandling> get_ReferenceLoopHandling() { }

	public Required get_Required() { }

	public Action<object, object> get_SetIsSpecified() { }

	public Predicate<object> get_ShouldDeserialize() { }

	public Predicate<object> get_ShouldSerialize() { }

	public Nullable<TypeNameHandling> get_TypeNameHandling() { }

	public string get_UnderlyingName() { }

	public IValueProvider get_ValueProvider() { }

	public bool get_Writable() { }

	internal object GetResolvedDefaultValue() { }

	public void set_AttributeProvider(IAttributeProvider value) { }

	public void set_Converter(JsonConverter value) { }

	public void set_DeclaringType(Type value) { }

	public void set_DefaultValue(object value) { }

	public void set_DefaultValueHandling(Nullable<DefaultValueHandling> value) { }

	public void set_GetIsSpecified(Predicate<object> value) { }

	public void set_HasMemberAttribute(bool value) { }

	public void set_Ignored(bool value) { }

	public void set_IsReference(Nullable<bool> value) { }

	public void set_ItemConverter(JsonConverter value) { }

	public void set_ItemIsReference(Nullable<bool> value) { }

	public void set_ItemReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	public void set_ItemTypeNameHandling(Nullable<TypeNameHandling> value) { }

	public void set_MemberConverter(JsonConverter value) { }

	public void set_NullValueHandling(Nullable<NullValueHandling> value) { }

	public void set_ObjectCreationHandling(Nullable<ObjectCreationHandling> value) { }

	public void set_Order(Nullable<int> value) { }

	internal void set_PropertyContract(JsonContract value) { }

	public void set_PropertyName(string value) { }

	public void set_PropertyType(Type value) { }

	public void set_Readable(bool value) { }

	public void set_ReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	public void set_Required(Required value) { }

	public void set_SetIsSpecified(Action<object, object> value) { }

	public void set_ShouldDeserialize(Predicate<object> value) { }

	public void set_ShouldSerialize(Predicate<object> value) { }

	public void set_TypeNameHandling(Nullable<TypeNameHandling> value) { }

	public void set_UnderlyingName(string value) { }

	public void set_ValueProvider(IValueProvider value) { }

	public void set_Writable(bool value) { }

	public override string ToString() { }

	internal void WritePropertyName(JsonWriter writer) { }

}

