namespace Newtonsoft.Json.Schema;

[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
public class JsonSchemaResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonSchema, string> <>9__26_0; //Field offset: 0x8
		public static Func<string, string> <>9__26_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <GetId>b__26_0(JsonSchema s) { }

		internal string <GetId>b__26_1(string id) { }

	}

	[CompilerGenerated]
	private IList<JsonSchema> <LoadedSchemas>k__BackingField; //Field offset: 0x10

	public IList<JsonSchema> LoadedSchemas
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public JsonSchemaResolver() { }

	[CompilerGenerated]
	public IList<JsonSchema> get_LoadedSchemas() { }

	public virtual JsonSchema GetSchema(string reference) { }

	[CompilerGenerated]
	protected void set_LoadedSchemas(IList<JsonSchema> value) { }

}

