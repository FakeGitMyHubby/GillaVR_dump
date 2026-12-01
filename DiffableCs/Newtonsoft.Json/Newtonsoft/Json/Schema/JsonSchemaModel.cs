namespace Newtonsoft.Json.Schema;

internal class JsonSchemaModel
{
	private bool <Required>k__BackingField; //Field offset: 0x10
	private JsonSchemaType <Type>k__BackingField; //Field offset: 0x14
	private Nullable<int> <MinimumLength>k__BackingField; //Field offset: 0x18
	private Nullable<int> <MaximumLength>k__BackingField; //Field offset: 0x20
	private Nullable<double> <DivisibleBy>k__BackingField; //Field offset: 0x28
	private Nullable<double> <Minimum>k__BackingField; //Field offset: 0x38
	private Nullable<double> <Maximum>k__BackingField; //Field offset: 0x48
	private bool <ExclusiveMinimum>k__BackingField; //Field offset: 0x58
	private bool <ExclusiveMaximum>k__BackingField; //Field offset: 0x59
	private Nullable<int> <MinimumItems>k__BackingField; //Field offset: 0x5C
	private Nullable<int> <MaximumItems>k__BackingField; //Field offset: 0x64
	private IList<string> <Patterns>k__BackingField; //Field offset: 0x70
	private IList<JsonSchemaModel> <Items>k__BackingField; //Field offset: 0x78
	private IDictionary<string, JsonSchemaModel> <Properties>k__BackingField; //Field offset: 0x80
	private IDictionary<string, JsonSchemaModel> <PatternProperties>k__BackingField; //Field offset: 0x88
	private JsonSchemaModel <AdditionalProperties>k__BackingField; //Field offset: 0x90
	private JsonSchemaModel <AdditionalItems>k__BackingField; //Field offset: 0x98
	private bool <PositionalItemsValidation>k__BackingField; //Field offset: 0xA0
	private bool <AllowAdditionalProperties>k__BackingField; //Field offset: 0xA1
	private bool <AllowAdditionalItems>k__BackingField; //Field offset: 0xA2
	private bool <UniqueItems>k__BackingField; //Field offset: 0xA3
	private IList<JToken> <Enum>k__BackingField; //Field offset: 0xA8
	private JsonSchemaType <Disallow>k__BackingField; //Field offset: 0xB0

	public JsonSchemaModel AdditionalItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonSchemaModel AdditionalProperties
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

	public JsonSchemaType Disallow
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

	public bool ExclusiveMaximum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ExclusiveMinimum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<JsonSchemaModel> Items
	{
		 get { } //Length: 8
		 set { } //Length: 8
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

	public IDictionary<string, JsonSchemaModel> PatternProperties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<string> Patterns
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool PositionalItemsValidation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IDictionary<string, JsonSchemaModel> Properties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Required
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonSchemaType Type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool UniqueItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonSchemaModel() { }

	private static void Combine(JsonSchemaModel model, JsonSchema schema) { }

	public static JsonSchemaModel Create(IList<JsonSchema> schemata) { }

	public JsonSchemaModel get_AdditionalItems() { }

	public JsonSchemaModel get_AdditionalProperties() { }

	public bool get_AllowAdditionalItems() { }

	public bool get_AllowAdditionalProperties() { }

	public JsonSchemaType get_Disallow() { }

	public Nullable<double> get_DivisibleBy() { }

	public IList<JToken> get_Enum() { }

	public bool get_ExclusiveMaximum() { }

	public bool get_ExclusiveMinimum() { }

	public IList<JsonSchemaModel> get_Items() { }

	public Nullable<double> get_Maximum() { }

	public Nullable<int> get_MaximumItems() { }

	public Nullable<int> get_MaximumLength() { }

	public Nullable<double> get_Minimum() { }

	public Nullable<int> get_MinimumItems() { }

	public Nullable<int> get_MinimumLength() { }

	public IDictionary<string, JsonSchemaModel> get_PatternProperties() { }

	public IList<string> get_Patterns() { }

	public bool get_PositionalItemsValidation() { }

	public IDictionary<string, JsonSchemaModel> get_Properties() { }

	public bool get_Required() { }

	public JsonSchemaType get_Type() { }

	public bool get_UniqueItems() { }

	public void set_AdditionalItems(JsonSchemaModel value) { }

	public void set_AdditionalProperties(JsonSchemaModel value) { }

	public void set_AllowAdditionalItems(bool value) { }

	public void set_AllowAdditionalProperties(bool value) { }

	public void set_Disallow(JsonSchemaType value) { }

	public void set_DivisibleBy(Nullable<double> value) { }

	public void set_Enum(IList<JToken> value) { }

	public void set_ExclusiveMaximum(bool value) { }

	public void set_ExclusiveMinimum(bool value) { }

	public void set_Items(IList<JsonSchemaModel> value) { }

	public void set_Maximum(Nullable<double> value) { }

	public void set_MaximumItems(Nullable<int> value) { }

	public void set_MaximumLength(Nullable<int> value) { }

	public void set_Minimum(Nullable<double> value) { }

	public void set_MinimumItems(Nullable<int> value) { }

	public void set_MinimumLength(Nullable<int> value) { }

	public void set_PatternProperties(IDictionary<string, JsonSchemaModel> value) { }

	public void set_Patterns(IList<string> value) { }

	public void set_PositionalItemsValidation(bool value) { }

	public void set_Properties(IDictionary<string, JsonSchemaModel> value) { }

	public void set_Required(bool value) { }

	public void set_Type(JsonSchemaType value) { }

	public void set_UniqueItems(bool value) { }

}

