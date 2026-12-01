namespace Newtonsoft.Json;

public class JsonValidatingReader : JsonReader, T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, string> <>9__27_0; //Field offset: 0x8
		public static Func<string, bool> <>9__27_1; //Field offset: 0x10
		public static Func<JsonSchemaModel, bool> <>9__27_2; //Field offset: 0x18
		public static Func<KeyValuePair<string, JsonSchemaModel>, bool> <>9__28_0; //Field offset: 0x20
		public static Func<KeyValuePair<string, JsonSchemaModel>, string> <>9__28_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__27_0(string p) { }

		internal bool <.ctor>b__27_1(string p) { }

		internal bool <.ctor>b__27_2(JsonSchemaModel s) { }

		internal bool <GetRequiredProperties>b__28_0(KeyValuePair<string, JsonSchemaModel> p) { }

		internal string <GetRequiredProperties>b__28_1(KeyValuePair<string, JsonSchemaModel> p) { }

	}

	private class SchemaScope
	{
		private struct <WriteValueNotNullAsync>d__110 : KeyValuePair<uint, NetworkInputMeta>
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public Task task; //Field offset: 0x20
			public JsonTextWriter <>4__this; //Field offset: 0x28
			public Uri value; //Field offset: 0x30
			public CancellationToken cancellationToken; //Field offset: 0x38
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

			private void MoveNext() { }

			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly JTokenType _tokenType; //Field offset: 0x10
		private readonly IList<JsonSchemaModel> _schemas; //Field offset: 0x18
		private readonly Dictionary<string, bool> _requiredProperties; //Field offset: 0x20
		private string <CurrentPropertyName>k__BackingField; //Field offset: 0x28
		private int <ArrayItemCount>k__BackingField; //Field offset: 0x30
		private readonly bool <IsUniqueArray>k__BackingField; //Field offset: 0x34
		private readonly IList<JToken> <UniqueArrayItems>k__BackingField; //Field offset: 0x38
		private JTokenWriter <CurrentItemWriter>k__BackingField; //Field offset: 0x40

		public int ArrayItemCount
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public JTokenWriter CurrentItemWriter
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string CurrentPropertyName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool IsUniqueArray
		{
			 get { } //Length: 8
		}

		public Dictionary<string, bool> RequiredProperties
		{
			 get { } //Length: 8
		}

		public IList<JsonSchemaModel> Schemas
		{
			 get { } //Length: 8
		}

		public JTokenType TokenType
		{
			 get { } //Length: 8
		}

		public IList<JToken> UniqueArrayItems
		{
			 get { } //Length: 8
		}

		public SchemaScope(JTokenType tokenType, IList<JsonSchemaModel> schemas) { }

		public int get_ArrayItemCount() { }

		public JTokenWriter get_CurrentItemWriter() { }

		public string get_CurrentPropertyName() { }

		public bool get_IsUniqueArray() { }

		public Dictionary<string, bool> get_RequiredProperties() { }

		public IList<JsonSchemaModel> get_Schemas() { }

		public JTokenType get_TokenType() { }

		public IList<JToken> get_UniqueArrayItems() { }

		private IEnumerable<string> GetRequiredProperties(JsonSchemaModel schema) { }

		public void set_ArrayItemCount(int value) { }

		public void set_CurrentItemWriter(JTokenWriter value) { }

		public void set_CurrentPropertyName(string value) { }

	}

	private static readonly IList<JsonSchemaModel> EmptySchemaList; //Field offset: 0x0
	private readonly JsonReader _reader; //Field offset: 0x78
	private readonly Stack<SchemaScope> _stack; //Field offset: 0x80
	private JsonSchema _schema; //Field offset: 0x88
	private JsonSchemaModel _model; //Field offset: 0x90
	private SchemaScope _currentScope; //Field offset: 0x98
	private ValidationEventHandler ValidationEventHandler; //Field offset: 0xA0

	public event ValidationEventHandler ValidationEventHandler
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	private IList<JsonSchemaModel> CurrentMemberSchemas
	{
		 get { } //Length: 4384
	}

	private IList<JsonSchemaModel> CurrentSchemas
	{
		 get { } //Length: 24
	}

	public override int Depth
	{
		 get { } //Length: 32
	}

	private int Newtonsoft.Json.IJsonLineInfo.LineNumber
	{
		 get { } //Length: 184
	}

	private int Newtonsoft.Json.IJsonLineInfo.LinePosition
	{
		 get { } //Length: 184
	}

	public override string Path
	{
		 get { } //Length: 32
	}

	public override char QuoteChar
	{
		 get { } //Length: 32
		protected internal set { } //Length: 4
	}

	public JsonReader Reader
	{
		 get { } //Length: 8
	}

	public JsonSchema Schema
	{
		 get { } //Length: 8
		 set { } //Length: 152
	}

	public override JsonToken TokenType
	{
		 get { } //Length: 32
	}

	public override object Value
	{
		 get { } //Length: 32
	}

	public override Type ValueType
	{
		 get { } //Length: 32
	}

	private static JsonValidatingReader() { }

	public JsonValidatingReader(JsonReader reader) { }

	public void add_ValidationEventHandler(ValidationEventHandler value) { }

	public override void Close() { }

	private static double FloatingPointRemainder(double dividend, double divisor) { }

	private IList<JsonSchemaModel> get_CurrentMemberSchemas() { }

	private IList<JsonSchemaModel> get_CurrentSchemas() { }

	public override int get_Depth() { }

	public override string get_Path() { }

	public override char get_QuoteChar() { }

	public JsonReader get_Reader() { }

	public JsonSchema get_Schema() { }

	public override JsonToken get_TokenType() { }

	public override object get_Value() { }

	public override Type get_ValueType() { }

	private Nullable<JsonSchemaType> GetCurrentNodeSchemaType() { }

	private bool IsPropertyDefinied(JsonSchemaModel schema, string propertyName) { }

	private static bool IsZero(double value) { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	private bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	private void OnValidationEvent(JsonSchemaException exception) { }

	private SchemaScope Pop() { }

	private void ProcessValue() { }

	private void Push(SchemaScope scope) { }

	private void RaiseError(string message, JsonSchemaModel schema) { }

	public override bool Read() { }

	public override Nullable<bool> ReadAsBoolean() { }

	public override byte[] ReadAsBytes() { }

	public override Nullable<DateTime> ReadAsDateTime() { }

	public override Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	public override Nullable<decimal> ReadAsDecimal() { }

	public override Nullable<double> ReadAsDouble() { }

	public override Nullable<int> ReadAsInt32() { }

	public override string ReadAsString() { }

	public void remove_ValidationEventHandler(ValidationEventHandler value) { }

	protected internal override void set_QuoteChar(char value) { }

	public void set_Schema(JsonSchema value) { }

	private bool TestType(JsonSchemaModel currentSchema, JsonSchemaType currentType) { }

	private bool ValidateArray(JsonSchemaModel schema) { }

	private void ValidateBoolean(JsonSchemaModel schema) { }

	private void ValidateCurrentToken() { }

	private void ValidateEndArray(JsonSchemaModel schema) { }

	private void ValidateEndObject(JsonSchemaModel schema) { }

	private void ValidateFloat(JsonSchemaModel schema) { }

	private void ValidateInteger(JsonSchemaModel schema) { }

	private void ValidateNotDisallowed(JsonSchemaModel schema) { }

	private void ValidateNull(JsonSchemaModel schema) { }

	private bool ValidateObject(JsonSchemaModel schema) { }

	private void ValidatePropertyName(JsonSchemaModel schema) { }

	private void ValidateString(JsonSchemaModel schema) { }

	private void WriteToken(IList<JsonSchemaModel> schemas) { }

}

