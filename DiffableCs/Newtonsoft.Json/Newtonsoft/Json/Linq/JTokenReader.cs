namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
public class JTokenReader : JsonReader, ContainerPropertyBag<TransformOrigin>
{
	private readonly JToken _root; //Field offset: 0x78
	[Nullable(2)]
	private string _initialPath; //Field offset: 0x80
	[Nullable(2)]
	private JToken _parent; //Field offset: 0x88
	[Nullable(2)]
	private JToken _current; //Field offset: 0x90

	[Nullable(2)]
	public JToken CurrentToken
	{
		[NullableContext(2)]
		 get { } //Length: 8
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
		 get { } //Length: 244
	}

	public JTokenReader(JToken token) { }

	public JTokenReader(JToken token, string initialPath) { }

	[NullableContext(2)]
	public JToken get_CurrentToken() { }

	public override string get_Path() { }

	private Nullable<JsonToken> GetEndToken(JContainer c) { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	private int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	private bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	public override bool Read() { }

	private bool ReadInto(JContainer c) { }

	private bool ReadOver(JToken t) { }

	private bool ReadToEnd() { }

	[NullableContext(2)]
	private string SafeToString(object value) { }

	private bool SetEnd(JContainer c) { }

	private void SetToken(JToken token) { }

}

