namespace PlayFab.Json;

[GeneratedCode("simple-json", "1.0.0")]
public static class PlayFabSimpleJson
{
	public class PlayFabSimpleJsonCuztomization : PocoJsonSerializerStrategy
	{

		public PlayFabSimpleJsonCuztomization() { }

		public override object DeserializeObject(object value, Type type) { }

		protected override bool TrySerializeKnownTypes(object input, out object output) { }

	}

	[ThreadStatic]
	private static StringBuilder _serializeObjectBuilder; //Field offset: 0x80000000
	[ThreadStatic]
	private static StringBuilder _parseStringBuilder; //Field offset: 0x80000008
	private const int BUILDER_INIT = null; //Field offset: 0x0
	private static readonly char[] EscapeTable; //Field offset: 0x0
	private static readonly char[] EscapeCharacters; //Field offset: 0x8
	internal static readonly List<Type> NumberTypes; //Field offset: 0x10
	private static IJsonSerializerStrategy _currentJsonSerializerStrategy; //Field offset: 0x18
	private static PocoJsonSerializerStrategy _pocoJsonSerializerStrategy; //Field offset: 0x20

	public static IJsonSerializerStrategy CurrentJsonSerializerStrategy
	{
		 get { } //Length: 140
		 set { } //Length: 96
	}

	[EditorBrowsable(2)]
	public static PocoJsonSerializerStrategy PocoJsonSerializerStrategy
	{
		 get { } //Length: 168
	}

	private static PlayFabSimpleJson() { }

	private static string ConvertFromUtf32(int utf32) { }

	public static object DeserializeObject(string json) { }

	public static object DeserializeObject(string json, Type type, IJsonSerializerStrategy jsonSerializerStrategy = null) { }

	public static T DeserializeObject(string json, IJsonSerializerStrategy jsonSerializerStrategy = null) { }

	private static void EatWhitespace(string json, ref int index) { }

	public static string EscapeToJavascriptString(string jsonString) { }

	public static IJsonSerializerStrategy get_CurrentJsonSerializerStrategy() { }

	public static PocoJsonSerializerStrategy get_PocoJsonSerializerStrategy() { }

	private static int GetLastIndexOfNumber(string json, int index) { }

	private static bool IsNumeric(object value) { }

	private static TokenType LookAhead(string json, int index) { }

	private static TokenType NextToken(string json, ref int index) { }

	private static JsonArray ParseArray(string json, ref int index, ref bool success) { }

	private static object ParseNumber(string json, ref int index, ref bool success) { }

	private static IDictionary<string, object> ParseObject(string json, ref int index, ref bool success) { }

	private static string ParseString(string json, ref int index, ref bool success) { }

	private static object ParseValue(string json, ref int index, ref bool success) { }

	private static bool SerializeArray(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable anArray, StringBuilder builder) { }

	private static bool SerializeNumber(object number, StringBuilder builder) { }

	private static bool SerializeObject(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable keys, IEnumerable values, StringBuilder builder) { }

	public static string SerializeObject(object json, IJsonSerializerStrategy jsonSerializerStrategy = null) { }

	private static bool SerializeString(string aString, StringBuilder builder) { }

	private static bool SerializeValue(IJsonSerializerStrategy jsonSerializerStrategy, object value, StringBuilder builder) { }

	public static void set_CurrentJsonSerializerStrategy(IJsonSerializerStrategy value) { }

	public static bool TryDeserializeObject(string json, out object obj) { }

}

