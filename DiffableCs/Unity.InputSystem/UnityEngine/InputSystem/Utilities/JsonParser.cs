namespace UnityEngine.InputSystem.Utilities;

internal struct JsonParser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonValue, string> <>9__11_0; //Field offset: 0x8
		public static Func<KeyValuePair<string, JsonValue>, string> <>9__11_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__11_0(JsonValue x) { }

		internal string <ToString>b__11_1(KeyValuePair<string, JsonValue> pair) { }

	}

	public struct JsonString : Action<T>
	{
		public Substring text; //Field offset: 0x0
		public bool hasEscapes; //Field offset: 0x10

		public bool Equals(JsonString other) { }

		public override bool Equals(object obj) { }

		public override int GetHashCode() { }

		public static bool op_Equality(JsonString left, JsonString right) { }

		public static JsonString op_Implicit(string str) { }

		public static bool op_Inequality(JsonString left, JsonString right) { }

		public override string ToString() { }

	}

	public enum JsonValueType : int
	{
		None = null,
		Bool = null,
		Real = null,
		Integer = null,
		String = null,
		Array = null,
		Object = null,
		Any = null,
	}

	private readonly string m_Text; //Field offset: 0x0
	private readonly int m_Length; //Field offset: 0x8
	private int m_Position; //Field offset: 0xC
	private bool m_MatchAnyElementInArray; //Field offset: 0x10
	private bool m_DryRun; //Field offset: 0x11

	public bool isAtEnd
	{
		 get { } //Length: 16
	}

	public JsonParser(string json) { }

	public bool CurrentPropertyHasValueEqualTo(JsonValue expectedValue) { }

	public bool get_isAtEnd() { }

	public bool NavigateToProperty(string path) { }

	public bool ParseArrayValue(out JsonValue result) { }

	public bool ParseBooleanValue(out JsonValue result) { }

	public bool ParseNullValue(out JsonValue result) { }

	public bool ParseNumber(out JsonValue result) { }

	public bool ParseObjectValue(out JsonValue result) { }

	public bool ParseStringValue(out JsonValue result) { }

	public bool ParseToken(char token) { }

	public bool ParseValue() { }

	public bool ParseValue(out JsonValue result) { }

	public void Reset() { }

	private bool SkipString(string text) { }

	public bool SkipToValue() { }

	private void SkipWhitespace() { }

	public override string ToString() { }

}

