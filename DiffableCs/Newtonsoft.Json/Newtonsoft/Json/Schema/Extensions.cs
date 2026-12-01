namespace Newtonsoft.Json.Schema;

public static class Extensions
{
	private sealed class <>c__DisplayClass0_0
	{
		public bool valid; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal void <IsValid>b__0(object sender, ValidationEventArgs args) { }

	}

	private sealed class <>c__DisplayClass22_0
	{
		public Type type; //Field offset: 0x10
		public Func<object> defaultConstructor; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal object <GetCreator>b__0(object[] parameters) { }

	}


	public static bool IsValid(JToken source, JsonSchema schema) { }

	public static bool IsValid(JToken source, JsonSchema schema, out IList<string> errorMessages) { }

	public static void Validate(JToken source, JsonSchema schema) { }

	public static void Validate(JToken source, JsonSchema schema, ValidationEventHandler validationEventHandler) { }

}

