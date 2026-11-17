namespace Newtonsoft.Json.Schema;

[Extension]
[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
public static class Extensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public bool valid; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal void <IsValid>b__0(object sender, ValidationEventArgs args) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public Type type; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<object> defaultConstructor; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal object <GetCreator>b__0(object[] parameters) { }

	}


	[Extension]
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public static bool IsValid(JToken source, JsonSchema schema) { }

	[Extension]
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public static bool IsValid(JToken source, JsonSchema schema, out IList<string> errorMessages) { }

	[Extension]
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public static void Validate(JToken source, JsonSchema schema) { }

	[Extension]
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public static void Validate(JToken source, JsonSchema schema, ValidationEventHandler validationEventHandler) { }

}

