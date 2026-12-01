namespace Newtonsoft.Json.Serialization;

internal class TraceJsonReader : JsonReader, T
{
	private readonly JsonReader _innerReader; //Field offset: 0x78
	private readonly JsonTextWriter _textWriter; //Field offset: 0x80
	private readonly StringWriter _sw; //Field offset: 0x88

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
		protected internal set { } //Length: 32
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

	public TraceJsonReader(JsonReader innerReader) { }

	public override void Close() { }

	public override int get_Depth() { }

	public override string get_Path() { }

	public override char get_QuoteChar() { }

	public override JsonToken get_TokenType() { }

	public override object get_Value() { }

	public override Type get_ValueType() { }

	public string GetDeserializedJsonMessage() { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	private bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	public override bool Read() { }

	public override Nullable<bool> ReadAsBoolean() { }

	public override byte[] ReadAsBytes() { }

	public override Nullable<DateTime> ReadAsDateTime() { }

	public override Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	public override Nullable<decimal> ReadAsDecimal() { }

	public override Nullable<double> ReadAsDouble() { }

	public override Nullable<int> ReadAsInt32() { }

	public override string ReadAsString() { }

	protected internal override void set_QuoteChar(char value) { }

	public void WriteCurrentToken() { }

}

