namespace Newtonsoft.Json.Linq;

public class JProperty : JContainer
{
	private sealed class <GetEnumerator>d__1 : KeyValue<TKey, TValue>, T, KeyValue<TKey, TValue>
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		public JPropertyList <>4__this; //Field offset: 0x20

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetEnumerator>d__1(int <>1__state) { }

		private bool MoveNext() { }

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private struct <LoadAsync>d__4 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JProperty> <>t__builder; //Field offset: 0x8
		public JsonReader reader; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JsonLoadSettings settings; //Field offset: 0x30
		private JProperty <p>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class JPropertyList : T, KeyValue<TKey, TValue>, T, KeyValue<DrawKey, int>
	{
		private struct <LoadAsync>d__2 : KeyValue<TKey, TValue>
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<JObject> <>t__builder; //Field offset: 0x8
			public JsonReader reader; //Field offset: 0x20
			public CancellationToken cancellationToken; //Field offset: 0x28
			public JsonLoadSettings settings; //Field offset: 0x30
			private JObject <o>5__2; //Field offset: 0x38
			private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40
			private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

			private void MoveNext() { }

			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		internal JToken _token; //Field offset: 0x10

		public int Count
		{
			 get { } //Length: 16
		}

		public bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public JToken Item
		{
			 get { } //Length: 68
			 set { } //Length: 72
		}

		public JPropertyList() { }

		public void Add(JToken item) { }

		public void Clear() { }

		public bool Contains(JToken item) { }

		public void CopyTo(JToken[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public JToken get_Item(int index) { }

		public IEnumerator<JToken> GetEnumerator() { }

		public int IndexOf(JToken item) { }

		public void Insert(int index, JToken item) { }

		public bool Remove(JToken item) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, JToken value) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private readonly JPropertyList _content; //Field offset: 0x58
	private readonly string _name; //Field offset: 0x60

	protected override IList<JToken> ChildrenTokens
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public override JTokenType Type
	{
		 get { } //Length: 8
	}

	public JToken Value
	{
		 get { } //Length: 24
		 set { } //Length: 132
	}

	public JProperty(string name, object content) { }

	public JProperty(string name, object[] content) { }

	public JProperty(JProperty other) { }

	internal JProperty(JProperty other, JsonCloneSettings settings) { }

	internal JProperty(string name) { }

	internal override void ClearItems() { }

	internal override JToken CloneToken(JsonCloneSettings settings) { }

	internal override bool ContainsItem(JToken item) { }

	internal override bool DeepEquals(JToken node) { }

	protected override IList<JToken> get_ChildrenTokens() { }

	public string get_Name() { }

	public override JTokenType get_Type() { }

	public JToken get_Value() { }

	internal override int GetDeepHashCode() { }

	internal override JToken GetItem(int index) { }

	internal override int IndexOfItem(JToken item) { }

	internal override bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	public static JProperty Load(JsonReader reader) { }

	public static JProperty Load(JsonReader reader, JsonLoadSettings settings) { }

	public static Task<JProperty> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = null) { }

	public static Task<JProperty> LoadAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

	internal override void MergeItem(object content, JsonMergeSettings settings) { }

	internal override bool RemoveItem(JToken item) { }

	internal override void RemoveItemAt(int index) { }

	public void set_Value(JToken value) { }

	internal override void SetItem(int index, JToken item) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	private Task WriteToAsync(Task task, JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

	private Task WriteValueAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

