namespace Newtonsoft.Json.Linq;

public class JConstructor : JContainer
{
	private struct <LoadAsync>d__2 : KeyValuePair<__Canon, uint>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JConstructor> <>t__builder; //Field offset: 0x8
		public JsonReader reader; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JsonLoadSettings settings; //Field offset: 0x30
		private JConstructor <c>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WriteToAsync>d__0 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonWriter writer; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JArray <>4__this; //Field offset: 0x30
		public JsonConverter[] converters; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		private int <i>5__2; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private string _name; //Field offset: 0x58
	private readonly List<JToken> _values; //Field offset: 0x60

	protected override IList<JToken> ChildrenTokens
	{
		 get { } //Length: 8
	}

	public override JToken Item
	{
		 get { } //Length: 272
		 set { } //Length: 280
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override JTokenType Type
	{
		 get { } //Length: 8
	}

	internal JConstructor(JConstructor other, JsonCloneSettings settings) { }

	public JConstructor() { }

	public JConstructor(JConstructor other) { }

	public JConstructor(string name) { }

	public JConstructor(string name, object[] content) { }

	public JConstructor(string name, object content) { }

	internal override JToken CloneToken(JsonCloneSettings settings = null) { }

	internal override bool DeepEquals(JToken node) { }

	protected override IList<JToken> get_ChildrenTokens() { }

	public override JToken get_Item(object key) { }

	public string get_Name() { }

	public override JTokenType get_Type() { }

	internal override int GetDeepHashCode() { }

	internal override int IndexOfItem(JToken item) { }

	public static JConstructor Load(JsonReader reader, JsonLoadSettings settings) { }

	public static JConstructor Load(JsonReader reader) { }

	public static Task<JConstructor> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = null) { }

	public static Task<JConstructor> LoadAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

	internal override void MergeItem(object content, JsonMergeSettings settings) { }

	public override void set_Item(object key, JToken value) { }

	public void set_Name(string value) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

