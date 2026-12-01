namespace Newtonsoft.Json.Schema;

internal class JsonSchemaNode
{
	private sealed class <>c__DisplayClass23_0
	{
		public Type type; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal bool <GenerateInternal>b__0(TypeSchema tc) { }

	}

	private readonly string <Id>k__BackingField; //Field offset: 0x10
	private readonly ReadOnlyCollection<JsonSchema> <Schemas>k__BackingField; //Field offset: 0x18
	private readonly Dictionary<string, JsonSchemaNode> <Properties>k__BackingField; //Field offset: 0x20
	private readonly Dictionary<string, JsonSchemaNode> <PatternProperties>k__BackingField; //Field offset: 0x28
	private readonly List<JsonSchemaNode> <Items>k__BackingField; //Field offset: 0x30
	private JsonSchemaNode <AdditionalProperties>k__BackingField; //Field offset: 0x38
	private JsonSchemaNode <AdditionalItems>k__BackingField; //Field offset: 0x40

	public JsonSchemaNode AdditionalItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonSchemaNode AdditionalProperties
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Id
	{
		 get { } //Length: 8
	}

	public List<JsonSchemaNode> Items
	{
		 get { } //Length: 8
	}

	public Dictionary<string, JsonSchemaNode> PatternProperties
	{
		 get { } //Length: 8
	}

	public Dictionary<string, JsonSchemaNode> Properties
	{
		 get { } //Length: 8
	}

	public ReadOnlyCollection<JsonSchema> Schemas
	{
		 get { } //Length: 8
	}

	public JsonSchemaNode(JsonSchema schema) { }

	private JsonSchemaNode(JsonSchemaNode source, JsonSchema schema) { }

	public JsonSchemaNode Combine(JsonSchema schema) { }

	public JsonSchemaNode get_AdditionalItems() { }

	public JsonSchemaNode get_AdditionalProperties() { }

	public string get_Id() { }

	public List<JsonSchemaNode> get_Items() { }

	public Dictionary<string, JsonSchemaNode> get_PatternProperties() { }

	public Dictionary<string, JsonSchemaNode> get_Properties() { }

	public ReadOnlyCollection<JsonSchema> get_Schemas() { }

	public static string GetId(IEnumerable<JsonSchema> schemata) { }

	public void set_AdditionalItems(JsonSchemaNode value) { }

	public void set_AdditionalProperties(JsonSchemaNode value) { }

}

