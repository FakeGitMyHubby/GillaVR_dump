namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
public class JProperty : JContainer
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__1 : T, ConcurrentQueue<string>, T
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public JPropertyList <>4__this; //Field offset: 0x20

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__1(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <LoadAsync>d__4 : ConditionalWeakTable<TKey, TValue>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<JProperty> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonReader reader; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		public JsonLoadSettings settings; //Field offset: 0x30
		[Nullable(0)]
		private JProperty <p>5__2; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[DefaultMember("Item")]
	[Nullable(0)]
	private class JPropertyList : ConcurrentQueue<StringBuilder>, T, ConditionalWeakTable<TKey, TValue>, T
	{
		[CompilerGenerated]
		private struct <LoadAsync>d__2 : T
		{
			public int <>1__state; //Field offset: 0x0
			[Nullable(0)]
			public AsyncTaskMethodBuilder<JObject> <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public JsonReader reader; //Field offset: 0x20
			public CancellationToken cancellationToken; //Field offset: 0x28
			[Nullable(0)]
			public JsonLoadSettings settings; //Field offset: 0x30
			[Nullable(0)]
			private JObject <o>5__2; //Field offset: 0x38
			[Nullable(0)]
			private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40
			private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(2)]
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

		[IteratorStateMachine(typeof(<GetEnumerator>d__1))]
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
		[DebuggerStepThrough]
		 get { } //Length: 8
	}

	public override JTokenType Type
	{
		[DebuggerStepThrough]
		 get { } //Length: 8
	}

	public JToken Value
	{
		[DebuggerStepThrough]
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

	[NullableContext(2)]
	internal override bool ContainsItem(JToken item) { }

	internal override bool DeepEquals(JToken node) { }

	protected override IList<JToken> get_ChildrenTokens() { }

	[DebuggerStepThrough]
	public string get_Name() { }

	[DebuggerStepThrough]
	public override JTokenType get_Type() { }

	[DebuggerStepThrough]
	public JToken get_Value() { }

	internal override int GetDeepHashCode() { }

	internal override JToken GetItem(int index) { }

	[NullableContext(2)]
	internal override int IndexOfItem(JToken item) { }

	[NullableContext(2)]
	internal override bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	public static JProperty Load(JsonReader reader) { }

	public static JProperty Load(JsonReader reader, JsonLoadSettings settings) { }

	[AsyncStateMachine(typeof(<LoadAsync>d__4))]
	public static Task<JProperty> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = null) { }

	public static Task<JProperty> LoadAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

	internal override void MergeItem(object content, JsonMergeSettings settings) { }

	[NullableContext(2)]
	internal override bool RemoveItem(JToken item) { }

	internal override void RemoveItemAt(int index) { }

	public void set_Value(JToken value) { }

	[NullableContext(2)]
	internal override void SetItem(int index, JToken item) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	[AsyncStateMachine(typeof(<WriteToAsync>d__1))]
	private Task WriteToAsync(Task task, JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

	private Task WriteValueAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

