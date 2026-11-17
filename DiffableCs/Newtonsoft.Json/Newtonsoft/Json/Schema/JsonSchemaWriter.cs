namespace Newtonsoft.Json.Schema;

[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
internal class JsonSchemaWriter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public string reference; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <GetSchema>b__0(JsonSchema s) { }

		internal bool <GetSchema>b__1(JsonSchema s) { }

	}

	private readonly JsonWriter _writer; //Field offset: 0x10
	private readonly JsonSchemaResolver _resolver; //Field offset: 0x18

	public JsonSchemaWriter(JsonWriter writer, JsonSchemaResolver resolver) { }

	private void ReferenceOrWriteSchema(JsonSchema schema) { }

	private void WriteItems(JsonSchema schema) { }

	private void WritePropertyIfNotNull(JsonWriter writer, string propertyName, object value) { }

	public void WriteSchema(JsonSchema schema) { }

	private void WriteSchemaDictionaryIfNotNull(JsonWriter writer, string propertyName, IDictionary<string, JsonSchema> properties) { }

	private void WriteType(string propertyName, JsonWriter writer, JsonSchemaType type) { }

}

