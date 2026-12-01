namespace Newtonsoft.Json.Schema;

public class JsonSchemaResolver
{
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

	private IList<JsonSchema> <LoadedSchemas>k__BackingField; //Field offset: 0x10

	public IList<JsonSchema> LoadedSchemas
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public JsonSchemaResolver() { }

	public IList<JsonSchema> get_LoadedSchemas() { }

	public virtual JsonSchema GetSchema(string reference) { }

	protected void set_LoadedSchemas(IList<JsonSchema> value) { }

}

