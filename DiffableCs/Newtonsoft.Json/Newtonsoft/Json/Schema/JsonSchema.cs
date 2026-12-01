namespace Newtonsoft.Json.Schema;

public class JsonSchema
{
	private string <Id>k__BackingField; //Field offset: 0x10
	private string <Title>k__BackingField; //Field offset: 0x18
	private Nullable<bool> <Required>k__BackingField; //Field offset: 0x20
	private Nullable<bool> <ReadOnly>k__BackingField; //Field offset: 0x22
	private Nullable<bool> <Hidden>k__BackingField; //Field offset: 0x24
	private Nullable<bool> <Transient>k__BackingField; //Field offset: 0x26
	private string <Description>k__BackingField; //Field offset: 0x28
	private Nullable<JsonSchemaType> <Type>k__BackingField; //Field offset: 0x30
	private string <Pattern>k__BackingField; //Field offset: 0x38
	private Nullable<int> <MinimumLength>k__BackingField; //Field offset: 0x40
	private Nullable<int> <MaximumLength>k__BackingField; //Field offset: 0x48
	private Nullable<double> <DivisibleBy>k__BackingField; //Field offset: 0x50
	private Nullable<double> <Minimum>k__BackingField; //Field offset: 0x60
	private Nullable<double> <Maximum>k__BackingField; //Field offset: 0x70
	private Nullable<bool> <ExclusiveMinimum>k__BackingField; //Field offset: 0x80
	private Nullable<bool> <ExclusiveMaximum>k__BackingField; //Field offset: 0x82
	private Nullable<int> <MinimumItems>k__BackingField; //Field offset: 0x84
	private Nullable<int> <MaximumItems>k__BackingField; //Field offset: 0x8C
	private IList<JsonSchema> <Items>k__BackingField; //Field offset: 0x98
	private bool <PositionalItemsValidation>k__BackingField; //Field offset: 0xA0
	private JsonSchema <AdditionalItems>k__BackingField; //Field offset: 0xA8
	private bool <AllowAdditionalItems>k__BackingField; //Field offset: 0xB0
	private bool <UniqueItems>k__BackingField; //Field offset: 0xB1
	private IDictionary<string, JsonSchema> <Properties>k__BackingField; //Field offset: 0xB8
	private JsonSchema <AdditionalProperties>k__BackingField; //Field offset: 0xC0
	private IDictionary<string, JsonSchema> <PatternProperties>k__BackingField; //Field offset: 0xC8
	private bool <AllowAdditionalProperties>k__BackingField; //Field offset: 0xD0
	private string <Requires>k__BackingField; //Field offset: 0xD8
	private IList<JToken> <Enum>k__BackingField; //Field offset: 0xE0
	private Nullable<JsonSchemaType> <Disallow>k__BackingField; //Field offset: 0xE8
	private JToken <Default>k__BackingField; //Field offset: 0xF0
	private IList<JsonSchema> <Extends>k__BackingField; //Field offset: 0xF8
	private string <Format>k__BackingField; //Field offset: 0x100
	private string <Location>k__BackingField; //Field offset: 0x108
	private readonly string _internalId; //Field offset: 0x110
	private string <DeferredReference>k__BackingField; //Field offset: 0x118
	private bool <ReferencesResolved>k__BackingField; //Field offset: 0x120

	public JsonSchema AdditionalItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonSchema AdditionalProperties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool AllowAdditionalItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool AllowAdditionalProperties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JToken Default
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string DeferredReference
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public string Description
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<JsonSchemaType> Disallow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<double> DivisibleBy
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public IList<JToken> Enum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> ExclusiveMaximum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> ExclusiveMinimum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<JsonSchema> Extends
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Format
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Nullable<bool> Hidden
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Id
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string InternalId
	{
		 get { } //Length: 8
	}

	public IList<JsonSchema> Items
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string Location
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Nullable<double> Maximum
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public Nullable<int> MaximumItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<int> MaximumLength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<double> Minimum
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public Nullable<int> MinimumItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<int> MinimumLength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Pattern
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IDictionary<string, JsonSchema> PatternProperties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool PositionalItemsValidation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IDictionary<string, JsonSchema> Properties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> ReadOnly
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool ReferencesResolved
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> Required
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Requires
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Title
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> Transient
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<JsonSchemaType> Type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool UniqueItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonSchema() { }

	public JsonSchema get_AdditionalItems() { }

	public JsonSchema get_AdditionalProperties() { }

	public bool get_AllowAdditionalItems() { }

	public bool get_AllowAdditionalProperties() { }

	public JToken get_Default() { }

	internal string get_DeferredReference() { }

	public string get_Description() { }

	public Nullable<JsonSchemaType> get_Disallow() { }

	public Nullable<double> get_DivisibleBy() { }

	public IList<JToken> get_Enum() { }

	public Nullable<bool> get_ExclusiveMaximum() { }

	public Nullable<bool> get_ExclusiveMinimum() { }

	public IList<JsonSchema> get_Extends() { }

	public string get_Format() { }

	public Nullable<bool> get_Hidden() { }

	public string get_Id() { }

	internal string get_InternalId() { }

	public IList<JsonSchema> get_Items() { }

	internal string get_Location() { }

	public Nullable<double> get_Maximum() { }

	public Nullable<int> get_MaximumItems() { }

	public Nullable<int> get_MaximumLength() { }

	public Nullable<double> get_Minimum() { }

	public Nullable<int> get_MinimumItems() { }

	public Nullable<int> get_MinimumLength() { }

	public string get_Pattern() { }

	public IDictionary<string, JsonSchema> get_PatternProperties() { }

	public bool get_PositionalItemsValidation() { }

	public IDictionary<string, JsonSchema> get_Properties() { }

	public Nullable<bool> get_ReadOnly() { }

	internal bool get_ReferencesResolved() { }

	public Nullable<bool> get_Required() { }

	public string get_Requires() { }

	public string get_Title() { }

	public Nullable<bool> get_Transient() { }

	public Nullable<JsonSchemaType> get_Type() { }

	public bool get_UniqueItems() { }

	public static JsonSchema Parse(string json, JsonSchemaResolver resolver) { }

	public static JsonSchema Parse(string json) { }

	public static JsonSchema Read(JsonReader reader, JsonSchemaResolver resolver) { }

	public static JsonSchema Read(JsonReader reader) { }

	public void set_AdditionalItems(JsonSchema value) { }

	public void set_AdditionalProperties(JsonSchema value) { }

	public void set_AllowAdditionalItems(bool value) { }

	public void set_AllowAdditionalProperties(bool value) { }

	public void set_Default(JToken value) { }

	internal void set_DeferredReference(string value) { }

	public void set_Description(string value) { }

	public void set_Disallow(Nullable<JsonSchemaType> value) { }

	public void set_DivisibleBy(Nullable<double> value) { }

	public void set_Enum(IList<JToken> value) { }

	public void set_ExclusiveMaximum(Nullable<bool> value) { }

	public void set_ExclusiveMinimum(Nullable<bool> value) { }

	public void set_Extends(IList<JsonSchema> value) { }

	public void set_Format(string value) { }

	public void set_Hidden(Nullable<bool> value) { }

	public void set_Id(string value) { }

	public void set_Items(IList<JsonSchema> value) { }

	internal void set_Location(string value) { }

	public void set_Maximum(Nullable<double> value) { }

	public void set_MaximumItems(Nullable<int> value) { }

	public void set_MaximumLength(Nullable<int> value) { }

	public void set_Minimum(Nullable<double> value) { }

	public void set_MinimumItems(Nullable<int> value) { }

	public void set_MinimumLength(Nullable<int> value) { }

	public void set_Pattern(string value) { }

	public void set_PatternProperties(IDictionary<string, JsonSchema> value) { }

	public void set_PositionalItemsValidation(bool value) { }

	public void set_Properties(IDictionary<string, JsonSchema> value) { }

	public void set_ReadOnly(Nullable<bool> value) { }

	internal void set_ReferencesResolved(bool value) { }

	public void set_Required(Nullable<bool> value) { }

	public void set_Requires(string value) { }

	public void set_Title(string value) { }

	public void set_Transient(Nullable<bool> value) { }

	public void set_Type(Nullable<JsonSchemaType> value) { }

	public void set_UniqueItems(bool value) { }

	public override string ToString() { }

	public void WriteTo(JsonWriter writer, JsonSchemaResolver resolver) { }

	public void WriteTo(JsonWriter writer) { }

}

