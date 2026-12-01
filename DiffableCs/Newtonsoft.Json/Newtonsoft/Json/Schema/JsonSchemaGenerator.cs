namespace Newtonsoft.Json.Schema;

public class JsonSchemaGenerator
{
	private sealed class <>c__DisplayClass23_0
	{
		public JsonSchemaType type; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal bool <MapType>b__0(KeyValuePair<string, JsonSchemaType> kv) { }

	}

	private class TypeSchema
	{
		private readonly Type <Type>k__BackingField; //Field offset: 0x10
		private readonly JsonSchema <Schema>k__BackingField; //Field offset: 0x18

		public JsonSchema Schema
		{
			 get { } //Length: 8
		}

		public Type Type
		{
			 get { } //Length: 8
		}

		public TypeSchema(Type type, JsonSchema schema) { }

		public JsonSchema get_Schema() { }

		public Type get_Type() { }

	}

	private UndefinedSchemaIdHandling <UndefinedSchemaIdHandling>k__BackingField; //Field offset: 0x10
	private IContractResolver _contractResolver; //Field offset: 0x18
	private JsonSchemaResolver _resolver; //Field offset: 0x20
	private readonly IList<TypeSchema> _stack; //Field offset: 0x28
	private JsonSchema _currentSchema; //Field offset: 0x30

	public IContractResolver ContractResolver
	{
		 get { } //Length: 148
		 set { } //Length: 8
	}

	private JsonSchema CurrentSchema
	{
		 get { } //Length: 8
	}

	public UndefinedSchemaIdHandling UndefinedSchemaIdHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonSchemaGenerator() { }

	private JsonSchemaType AddNullType(JsonSchemaType type, Required valueRequired) { }

	public JsonSchema Generate(Type type, bool rootSchemaNullable) { }

	public JsonSchema Generate(Type type, JsonSchemaResolver resolver) { }

	public JsonSchema Generate(Type type) { }

	public JsonSchema Generate(Type type, JsonSchemaResolver resolver, bool rootSchemaNullable) { }

	private JsonSchema GenerateInternal(Type type, Required valueRequired, bool required) { }

	private void GenerateISerializableContract(Type type, JsonISerializableContract contract) { }

	private void GenerateObjectSchema(Type type, JsonObjectContract contract) { }

	public IContractResolver get_ContractResolver() { }

	private JsonSchema get_CurrentSchema() { }

	public UndefinedSchemaIdHandling get_UndefinedSchemaIdHandling() { }

	private string GetDescription(Type type) { }

	private JsonSchemaType GetJsonSchemaType(Type type, Required valueRequired) { }

	private string GetTitle(Type type) { }

	private string GetTypeId(Type type, bool explicitOnly) { }

	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag) { }

	internal static bool HasFlag(Nullable<JsonSchemaType> value, JsonSchemaType flag) { }

	private TypeSchema Pop() { }

	private void Push(TypeSchema typeSchema) { }

	public void set_ContractResolver(IContractResolver value) { }

	public void set_UndefinedSchemaIdHandling(UndefinedSchemaIdHandling value) { }

}

